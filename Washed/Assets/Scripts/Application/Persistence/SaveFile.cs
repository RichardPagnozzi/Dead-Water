using System;
using System.IO;

namespace DeadWater.Application.Persistence
{
    internal sealed class SaveFile<T> where T : class
    {
        private enum CommitMode
        {
            Create,
            Replace,
            Recover
        }

        private readonly string _path;
        private readonly string _backupPath;
        private readonly Action<T> _validate;

        internal bool Exists => File.Exists(_path) || File.Exists(_backupPath);

        // Pair each primary file with its own backup and validation rules.
        internal SaveFile(string path, Action<T> validate)
        {
            _path = path;
            _backupPath = Path.ChangeExtension(path, ".bak");
            _validate = validate;
        }

        // Restore only validated backup bytes and keep the backup intact during recovery.
        internal T LoadSave()
        {
            try
            {
                return DecodeAndValidate(File.ReadAllBytes(_path));
            }
            catch (Exception error) when (error is InvalidDataException or FileNotFoundException)
            {
                if (!File.Exists(_backupPath))
                {
                    throw;
                }

                byte[] backup = File.ReadAllBytes(_backupPath);
                T restored = DecodeAndValidate(backup);
                CommitBytes(backup, CommitMode.Recover);
                return restored;
            }
        }

        // Create a new file with a non-overwriting move even if another writer wins the race.
        internal void CreateSave(T data)
        {
            if (Exists)
            {
                throw new InvalidOperationException($"Save already exists at {_path}.");
            }

            _validate(data);
            CommitBytes(JsonSaveCodec.EncodeSave(data), CommitMode.Create);
        }

        // Verify the previous save before rotating it into the backup file.
        internal void WriteSave(T data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            _validate(data);
            byte[] bytes = JsonSaveCodec.EncodeSave(data);
            bool replacing = Exists;
            if (replacing)
            {
                LoadSave();
            }

            CommitBytes(bytes, replacing ? CommitMode.Replace : CommitMode.Create);
        }

        // Apply identical integrity checks to primary and backup data.
        private T DecodeAndValidate(byte[] bytes)
        {
            T data = JsonSaveCodec.DecodeSave<T>(bytes);
            _validate(data);
            return data;
        }

        // Flush beside the destination so the final move stays on the same filesystem.
        private void CommitBytes(byte[] bytes, CommitMode mode)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            string temporaryPath = $"{_path}.{Guid.NewGuid():N}.tmp";
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }

                if (mode != CommitMode.Create && File.Exists(_path))
                {
                    File.Replace(temporaryPath, _path, mode == CommitMode.Replace ? _backupPath : null);
                }
                else
                {
                    File.Move(temporaryPath, _path);
                }
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
