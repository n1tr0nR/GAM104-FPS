using UnityEngine;

namespace Enemies.Horror
{
    // Source - https://stackoverflow.com/a/57540047
// Posted by Iggy, modified by community. See post 'Timeline' for change history
// Retrieved 2026-11-18, License - CC BY-SA 4.0

    public class Path
    {
        public Vector3[] Points { get; private set; }
        public int Capacity => Points.Length;

        int head;

        public Path(int capacity)
        {
            head = 0;
            Points = new Vector3[capacity];
        }

        public void Resize()
        {
            var temp = new Vector3[Capacity * 2];

            for (var i = 0; i < temp.Length; i++)
            {
                temp[i] = i < Capacity ? Head(i + 1) : Tail();
            }

            head = Capacity - 1;

            Points = temp;
        }

        public void Add(Vector3 pos)
        {
            var prev = Mod(head, Capacity);

            Next();

            var next = Mod(head, Capacity);

            Points[next] = pos;
        }

        public Vector3 Head()
        {
            return Points[head];
        }

        public Vector3 Head(int index)
        {
            return Points[Mod(head + index, Capacity)];
        }

        public Vector3 Tail()
        {
            return Points[Mod(head + 1, Capacity)];
        }

        public Vector3 Tail(int index)
        {
            return Points[Mod(head + 1 + index, Capacity)];
        }

        void Next()
        {
            head++;
            head %= Capacity;
        }

        int Mod(int x, int m)
        {
            return (x % m + m) % m;
        }
    }
}