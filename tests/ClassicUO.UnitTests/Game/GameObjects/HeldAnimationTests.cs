#nullable enable

using ClassicUO.Game.GameObjects;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Game.GameObjects
{
    public class HeldAnimationTests
    {
        private const uint NOW = 10_000;

        [Fact]
        public void ThereIsNothingToReleaseAtFirst()
        {
            default(HeldAnimation).TryRelease(NOW).Should().BeFalse();
        }

        [Fact]
        public void AHeldSwingIsReleasedOnce()
        {
            HeldAnimation held = Hold(5);

            held.TryRelease(NOW + 300).Should().BeTrue();
            held.Group.Should().Be(5);
            held.TryRelease(NOW + 300).Should().BeFalse();
        }

        [Fact]
        public void AnOldSwingIsDropped()
        {
            HeldAnimation held = Hold(5);

            held.TryRelease(NOW + HeldAnimation.LIFETIME + 1).Should().BeFalse();
            held.TryRelease(NOW).Should().BeFalse();
        }

        [Fact]
        public void AClearedSwingIsNeverPlayed()
        {
            HeldAnimation held = Hold(5);
            held.Clear();

            held.TryRelease(NOW).Should().BeFalse();
        }

        [Fact]
        public void TheNewestSwingIsTheOneKept()
        {
            HeldAnimation held = Hold(5);
            held.Hold(NOW + 100, 6, 0, 0, 1, false, true);

            held.TryRelease(NOW + 300).Should().BeTrue();
            held.Group.Should().Be(6);
        }

        private static HeldAnimation Hold(byte group)
        {
            HeldAnimation held = default;
            held.Hold(NOW, group, 0, 0, 1, false, true);

            return held;
        }
    }
}
