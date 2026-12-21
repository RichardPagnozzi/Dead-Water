using System;
using System.Collections.Generic;
using System.Linq;
using DeadWater.Gameplay.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Tests
{
    public sealed class GameDatabaseTests
    {
        private sealed class TestDefinition : GameDefinition { }

        private GameDefinition _first;
        private GameDefinition _second;

        [SetUp]
        public void CreateDefinitions()
        {
            _first = ScriptableObject.CreateInstance<GameDefinition>();
            _second = ScriptableObject.CreateInstance<TestDefinition>();
            SetDefinitionId(_first, "first");
            SetDefinitionId(_second, "second");
        }

        [TearDown]
        public void DestroyDefinitions()
        {
            UnityEngine.Object.DestroyImmediate(_first);
            UnityEngine.Object.DestroyImmediate(_second);
        }

        private static void SetDefinitionId(GameDefinition definition, string id)
        {
            using var asset = new SerializedObject(definition);
            asset.FindProperty("id").stringValue = id;
            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void CatalogIsAvailableAndValid()
        {
            var catalog = Resources.Load<GameDatabase>(GameDatabase.ResourcePath);
            Assert.IsTrue(catalog != null);
            var definitions = catalog.CreateDefinitionIndex().GetAllDefinitions<GameDefinition>();
            CollectionAssert.AreEquivalent(AssetDatabase.FindAssets("t:GameDefinition", new[] { "Assets" }),
                definitions.Select(definition => definition.Id));
            foreach (var definition in definitions)
                Assert.AreEqual(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(definition)), definition.Id);
        }

        [Test]
        public void LookupsRespectTypeAndIdentity()
        {
            var index = new DefinitionIndex(new[] { _first, _second });
            Assert.AreSame(_second, index.GetDefinition<TestDefinition>("second"));
            Assert.AreEqual(2, index.GetAllDefinitions<GameDefinition>().Count);
            CollectionAssert.AreEqual(new[] { _second }, index.GetAllDefinitions<TestDefinition>());
            Assert.IsFalse(index.TryGetDefinition<TestDefinition>("first", out _));
            Assert.IsFalse(index.TryGetDefinition<GameDefinition>(null, out _));
            Assert.Throws<KeyNotFoundException>(() => index.GetDefinition<GameDefinition>("missing"));
        }

        [Test]
        public void RejectsDuplicateIdsAcrossTypes()
        {
            SetDefinitionId(_second, "first");
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first, _second }));
        }

        [Test]
        public void RejectsMissingReferencesAndBlankIds()
        {
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first, null }));
            SetDefinitionId(_first, " ");
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first }));
        }
    }
}
