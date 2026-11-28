using UnityEngine;

namespace Game.Client.Battle
{
    /// <summary>
    /// Put on the Battle scene root when it brings its own camera/ground, so
    /// <see cref="BattlePlaybackController"/> does not build a placeholder arena on top of it.
    /// Lives in its own file: Unity can only serialize a MonoBehaviour whose file name matches the class.
    /// </summary>
    public sealed class BattleArenaMarker : MonoBehaviour { }
}
