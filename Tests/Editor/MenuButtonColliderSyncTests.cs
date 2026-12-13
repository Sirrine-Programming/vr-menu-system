using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SirrineProgramming.VRMenu.Tests
{
    public class MenuButtonColliderSyncTests
    {
        [Test]
        public void ComponentHasItsOwnResolvableMonoScript()
        {
            var button = new GameObject("Menu button", typeof(RectTransform), typeof(BoxCollider));
            try
            {
                var component = button.AddComponent<MenuButtonColliderSync>();
                MonoScript script = MonoScript.FromMonoBehaviour(component);

                Assert.That(script, Is.Not.Null);
                Assert.That(script.GetClass(), Is.EqualTo(typeof(MenuButtonColliderSync)));
            }
            finally
            {
                Object.DestroyImmediate(button);
            }
        }
    }
}
