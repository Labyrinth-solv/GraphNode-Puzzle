using System;
using GraphNode.Editor.Validation;
using GraphNode.Foundation.Validation;
using NUnit.Framework;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    public sealed class ReferenceValidatorTests
    {
        [Serializable]
        private sealed class Nested
        {
            [SerializeField, Required] private Material material;
        }

        private sealed class Probe : ScriptableObject
        {
            [SerializeField, Required] private Material missing;
            [SerializeField] private Material optional;
            [SerializeField] private Nested nested = new Nested();
        }

        // bảo đảm validator thật sự thấy trường trống (không chỉ im lặng), kể cả trong lớp lồng
        [Test]
        public void Check_ReportsEmptyRequiredFields_IncludingNested()
        {
            var probe = ScriptableObject.CreateInstance<Probe>();
            try
            {
                var issues = ReferenceValidator.Check(probe, "probe");
                Assert.That(issues.Count, Is.EqualTo(2), ReferenceValidator.Format(issues));
                Assert.That(issues[0].Field, Is.EqualTo("missing"));
                Assert.That(issues[1].Field, Is.EqualTo("nested.material"));
            }
            finally { UnityEngine.Object.DestroyImmediate(probe); }
        }

        [Test]
        public void Project_HasNoMissingRequiredReferences()
        {
            var issues = ReferenceValidator.Run(ReferenceValidator.ScenePolicy.BuildScenes);
            Assert.That(issues, Is.Empty, ReferenceValidator.Format(issues));
        }
    }
}
