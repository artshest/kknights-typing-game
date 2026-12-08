using System;
using KK.Core.Typing;
using KK.App.Tests.Fakes;
using KK.App.Typing;
using NUnit.Framework;

namespace KK.App.Tests.Typing
{
    public class TypingRoundTests
    {
        private FakeTypingInput _input;
        private FakeClock _clock;
        private TypingRound _round;

        [SetUp]
        public void SetUp()
        {
            _input = new FakeTypingInput();
            _clock = new FakeClock();
            _round = new TypingRound(_input, _clock, new TypingSession("ab"));
        }

        [TearDown]
        public void TearDown()
        {
            _round.Dispose();
        }

        [Test]
        public void TextInput_CorrectChar_MovesCurrentIndex()
        {
            _input.Type('a');

            Assert.That(_round.Cursor.Index, Is.EqualTo(1));
        }

        [Test]
        public void GetStats_AfterInput_UsesCurrentTime()
        {
            _input.Type('a');

            _clock.Advance(30);

            Assert.That(_round.GetStats().Duration, Is.EqualTo(TimeSpan.FromSeconds(30)));
        }

        [Test]
        public void TextInput_CorrectCharAfterWrong_ResetsHasMistake()
        {
            _input.Type('x');
            _input.Type('a');

            Assert.That(_round.Cursor.HasMistake, Is.False);
        }

        [Test]
        public void TextInput_WrongChar_KeepsCurrentIndex()
        {
            _input.Type('x');

            Assert.That(_round.Cursor.Index, Is.EqualTo(0));
        }

        [Test]
        public void TextInput_WrongChar_IncreasesMistakes()
        {
            _input.Type('x');

            Assert.That(_round.GetStats().Mistakes, Is.EqualTo(1));
        }

        [Test]
        public void TextInput_WrongChar_SetsHasMistake()
        {
            _input.Type('x');

            Assert.That(_round.Cursor.HasMistake, Is.True);
        }

        [Test]
        public void Stats_BeforeInput_HasFullAccuracy()
        {
            Assert.That(_round.GetStats().Accuracy, Is.EqualTo(1));
        }

        [Test]
        public void GetStats_BeforeInput_KeepsZeroDuration()
        {
            _clock.Advance(30);

            Assert.That(_round.GetStats().Duration, Is.EqualTo(TimeSpan.Zero));
        }

        [Test]
        public void TextInput_LastChar_RaisesCompletedWithResult()
        {
            TypingResult? result = null;
            var events = new System.Collections.Generic.List<string>();
            _round.KeystrokeProcessed += (keystroke, _) => events.Add(keystroke.Typed.ToString());
            _round.Completed += stats =>
            {
                events.Add("Completed");
                result = stats;
            };

            _input.Type('a');
            _clock.Advance(2);
            _input.Type('b');
            _input.Type('c');

            Assert.That(events, Is.EqualTo(new[] { "a", "b", "Completed" }));
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Value.CorrectCount, Is.EqualTo(2));
            Assert.That(result.Value.Duration, Is.EqualTo(TimeSpan.FromSeconds(2)));
        }

        [Test]
        public void Dispose_UnsubscribesFromInput()
        {
            _round.Dispose();

            Assert.That(_input.HasSubscribers, Is.False);
        }
    }
}
