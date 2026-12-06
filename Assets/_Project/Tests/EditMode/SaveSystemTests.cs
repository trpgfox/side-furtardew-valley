using System;
using Furtardew.Core;
using NUnit.Framework;
using UnityEngine;

namespace Furtardew.Tests
{
    public sealed class SaveSystemTests
    {
        private sealed class Counter : ISaveable
        {
            [Serializable]
            private sealed class Data
            {
                public int value;
            }

            public Counter(string key) => SaveKey = key;

            public int Value;
            public string SaveKey { get; }
            public string CaptureState() => JsonUtility.ToJson(new Data { value = Value });
            public void RestoreState(string json) => Value = JsonUtility.FromJson<Data>(json).value;
        }

        [Test]
        public void SaveAndLoad_RoundTripsEveryRegisteredSystem()
        {
            var storage = new MemoryStorage();
            var saves = new SaveSystem(storage);
            var a = new Counter("a") { Value = 3 };
            var b = new Counter("b") { Value = 7 };
            saves.Register(a);
            saves.Register(b);

            saves.Save("slot");
            a.Value = 0;
            b.Value = 0;

            Assert.IsTrue(saves.TryLoad("slot"));
            Assert.AreEqual(3, a.Value);
            Assert.AreEqual(7, b.Value);
        }

        [Test]
        public void MissingSlot_ReturnsFalse()
        {
            Assert.IsFalse(new SaveSystem(new MemoryStorage()).TryLoad("nope"));
        }

        [Test]
        public void DuplicateKeys_AreRejected()
        {
            var saves = new SaveSystem(new MemoryStorage());
            saves.Register(new Counter("dup"));
            Assert.Throws<InvalidOperationException>(() => saves.Register(new Counter("dup")));
        }

        [Test]
        public void NewerVersion_IsRejected()
        {
            var saves = new SaveSystem(new MemoryStorage());
            string future = JsonUtility.ToJson(new SaveFile { version = SaveSystem.CurrentVersion + 1 });
            Assert.Throws<NotSupportedException>(() => saves.Deserialize(future));
        }

        [Test]
        public void XorShiftRandom_IsDeterministicAndRestorable()
        {
            var a = new XorShiftRandom(42);
            a.Range(0, 100);
            uint state = a.State;
            int expected = a.Range(0, 1000);

            var b = new XorShiftRandom(1) { State = state };
            Assert.AreEqual(expected, b.Range(0, 1000));
        }
    }
}
