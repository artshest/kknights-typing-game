using System;
using System.Collections.Generic;
using KK.App.Typing;
using KK.Core.Typing;
using KK.Presentation.Tests.Fakes;
using KK.Presentation.Typing;
using NUnit.Framework;
using R3;

namespace KK.Presentation.Tests.Typing
{
    public class TypingViewModelTests
    {
        private FakeTypingInput _input;
        private FakeClock _clock;
        private TypingRound _round;
        private TypingViewModel _viewModel;

        [SetUp]
        public void SetUp()
        {
            _input = new FakeTypingInput();
            _clock = new FakeClock();
            _round = new TypingRound(_input, _clock, new TypingSession("ab"));
            _viewModel = new TypingViewModel(_round);
        }

        [TearDown]
        public void TearDown()
        {
            _viewModel.Dispose();
            _round.Dispose();
        }

        [Test]
        public void CorrectCharAfterMistake_UpdatesCursorOnce()
        {
            var updates = new List<(int Index, bool HasMistake)>();
            using var subscription = _viewModel.Cursor.Subscribe(updates.Add);

            _input.Type('x');
            _input.Type('a');

            Assert.That(updates, Is.EqualTo(new[] { (0, false), (0, true), (1, false) }));
        }

        [Test]
        public void Stats_RepresentsRoundAfterInputAndTick()
        {
            _input.Type('x');
            Assert.That(_viewModel.Stats.CurrentValue.Mistakes, Is.EqualTo(1));

            _clock.Advance(30);
            _viewModel.Tick();

            Assert.That(_viewModel.Stats.CurrentValue.Duration, Is.EqualTo(TimeSpan.FromSeconds(30)));
        }
    }
}
