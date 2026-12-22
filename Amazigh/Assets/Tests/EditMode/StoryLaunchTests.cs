using LegendesAmazighes.Core;
using NUnit.Framework;

namespace LegendesAmazighes.Tests
{
    public class StoryLaunchTests
    {
        [TestCase(true, "Anzar", StoryLaunchResult.Ready)]
        [TestCase(false, "Anzar", StoryLaunchResult.Locked)]
        [TestCase(true, "", StoryLaunchResult.MissingScene)]
        [TestCase(true, "  ", StoryLaunchResult.MissingScene)]
        [TestCase(true, null, StoryLaunchResult.MissingScene)]
        [TestCase(false, null, StoryLaunchResult.Locked)]
        public void AStoryStartsOnlyWhenUnlockedAndLinkedToAScene(
            bool isUnlocked, string sceneName, StoryLaunchResult expected)
        {
            Assert.That(StoryLaunch.Check(isUnlocked, sceneName), Is.EqualTo(expected));
        }
    }
}
