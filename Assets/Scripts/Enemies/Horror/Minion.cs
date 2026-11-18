using UnityEngine;

namespace Enemies.Horror
{
    // Source - https://stackoverflow.com/a/57540047
// Posted by Iggy, modified by community. See post 'Timeline' for change history
// Retrieved 2026-11-18, License - CC BY-SA 4.0

    public class Minion : MonoBehaviour
    {
        int index;

        public void Init(int index)
        {
            this.index = index;
        }

        // Move the minion along the path
        public void MoveOnPath(Path path, float dist)
        {
            Vector2 prev = path.Head(-index);
            Vector2 next = path.Head(-index + 1);

            // Interpolate the position of the minion between the previous and the next point within the path. 'dist' is the distance between the 'head' of the path and the leader
            this.transform.position = Vector2.Lerp(prev, next, dist);
        }

        // Push the minion to avoid minions stepping on each other
        public void Push(Vector3 dir)
        {
            this.transform.position += (Vector3)dir;
        }
    }

}