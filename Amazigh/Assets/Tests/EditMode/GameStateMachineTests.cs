using LegendesAmazighes.Core;
using NUnit.Framework;

namespace LegendesAmazighes.Tests
{
    public class GameStateMachineTests
    {
        [TestCase(GameState.ExploringHub)]
        [TestCase(GameState.PlayingLevel)]
        public void ResumeReturnsToTheStateBeforeThePause(GameState before)
        {
            var states = new GameStateMachine(before);

            Assert.That(states.Pause(), Is.True);
            Assert.That(states.IsTimeFrozen, Is.True);

            Assert.That(states.Resume(), Is.True);
            Assert.That(states.Current, Is.EqualTo(before));
            Assert.That(states.IsTimeFrozen, Is.False);
        }

        [Test]
        public void MainMenuCannotBePaused()
        {
            var states = new GameStateMachine();

            Assert.That(states.Pause(), Is.False);
            Assert.That(states.Current, Is.EqualTo(GameState.MainMenu));
        }

        [Test]
        public void ResumeDoesNothingWhenNotPaused()
        {
            var states = new GameStateMachine(GameState.ExploringHub);

            Assert.That(states.Resume(), Is.False);
            Assert.That(states.Current, Is.EqualTo(GameState.ExploringHub));
        }

        [Test]
        public void GoingBackToTheMenuFromAPauseUnfreezesTime()
        {
            var states = new GameStateMachine(GameState.PlayingLevel);
            states.Pause();

            Assert.That(states.ChangeTo(GameState.MainMenu), Is.True);
            Assert.That(states.IsTimeFrozen, Is.False);
        }

        [Test]
        public void ChangingToTheSameStateIsIgnored()
        {
            var states = new GameStateMachine(GameState.PlayingLevel);

            Assert.That(states.ChangeTo(GameState.PlayingLevel), Is.False);
        }

        [Test]
        public void PausingTwiceKeepsTheOriginalState()
        {
            var states = new GameStateMachine(GameState.ExploringHub);
            states.Pause();

            Assert.That(states.Pause(), Is.False);
            states.Resume();
            Assert.That(states.Current, Is.EqualTo(GameState.ExploringHub));
        }
    }
}
