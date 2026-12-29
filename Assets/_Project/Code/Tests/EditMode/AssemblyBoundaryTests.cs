using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.Compilation;

namespace Museum.Tests.EditMode
{
    public sealed class AssemblyBoundaryTests
    {
        // Inspect compiler inputs. An unused engine reference won't appear in the output DLL.
        [TestCase("Museum.Core", AssembliesType.Editor)]
        [TestCase("Museum.Core", AssembliesType.Player)]
        [TestCase("Museum.Common", AssembliesType.Editor)]
        [TestCase("Museum.Common", AssembliesType.Player)]
        public void ModuleCompilesWithoutEngineOrProjectDependencies(string name, AssembliesType target)
        {
            var module = CompilationPipeline.GetAssemblies(target).Single(a => a.name == name);
            Assert.That(module.assemblyReferences.Select(a => a.name), Is.Empty);

            var forbidden = module.compiledAssemblyReferences
                .Select(Path.GetFileNameWithoutExtension)
                .Where(id => id == "UnityEngine" || id.StartsWith("UnityEngine.", StringComparison.Ordinal)
                    || id == "UnityEditor" || id.StartsWith("UnityEditor.", StringComparison.Ordinal)
                    || id == "nunit.framework");
            Assert.That(forbidden, Is.Empty);
        }

        [Test]
        public void EditModeTestsAreExcludedFromThePlayer()
        {
            var name = typeof(AssemblyBoundaryTests).Assembly.GetName().Name;
            var player = CompilationPipeline.GetAssemblies(AssembliesType.Player);
            Assert.That(player.Select(a => a.name), Does.Not.Contain(name));
        }
    }
}
