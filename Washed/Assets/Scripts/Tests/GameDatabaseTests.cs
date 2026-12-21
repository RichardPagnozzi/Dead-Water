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

        // Create temporary base and derived definitions for each test.
        [SetUp]
        public void CreateDefinitions()
        {
            _first = ScriptableObject.CreateInstance<GameDefinition>();
            _second = ScriptableObject.CreateInstance<TestDefinition>();
            SetDefinitionId(_first, "first");
            SetDefinitionId(_second, "second");
        }

        // Release the temporary ScriptableObjects after each test.
        [TearDown]
        public void DestroyDefinitions()
        {
            UnityEngine.Object.DestroyImmediate(_first);
            UnityEngine.Object.DestroyImmediate(_second);
        }

        // Assign an ID without creating an asset on disk.
        private static void SetDefinitionId(GameDefinition definition, string id)
        {
            using var asset = new SerializedObject(definition);
            asset.FindProperty("id").stringValue = id;
            asset.ApplyModifiedPropertiesWithoutUndo();
        }

        // Verify that every definition asset appears under its own GUID.
        [Test]
        public void CatalogIsAvailableAndValid()
        {
            var catalog = GameDatabase.LoadGameDatabase();
            Assert.IsTrue(catalog != null);
            var definitions = catalog.CreateDefinitionIndex().GetAllDefinitions<GameDefinition>();
            CollectionAssert.AreEquivalent(AssetDatabase.FindAssets("t:GameDefinition", new[] { "Assets" }),
                definitions.Select(definition => definition.Id));
            foreach (var definition in definitions)
            {
                Assert.AreEqual(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(definition)), definition.Id);
            }
        }

        // Check typed lookups, missing IDs, and derived definitions.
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

        // Ensure different definition types cannot share an ID.
        [Test]
        public void RejectsDuplicateIdsAcrossTypes()
        {
            SetDefinitionId(_second, "first");
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first, _second }));
        }

        // Reject missing assets and whitespace-only IDs.
        [Test]
        public void RejectsMissingReferencesAndBlankIds()
        {
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first, null }));
            SetDefinitionId(_first, " ");
            Assert.Throws<InvalidOperationException>(() => new DefinitionIndex(new[] { _first }));
        }
    }
}
