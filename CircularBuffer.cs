using System.Collections.Concurrent;

namespace ImageConvert
{
    public class CircularBuffer<T>
    {
 
///#I've provided an example of `ImagesCircularBuffer`. The suggestion applies to both `ScalesCircularBuffer` and `ImagesCircularBuffer`.

/*### Changes

*   Added a private readonly object named `lockObject`.
*   Made `VoidQueue` publicly accessible as a property.

The updated classes look like this:*/
        private readonly ConcurrentQueue<T> queue = new ConcurrentQueue<T>();

        private readonly object lockObject = new object();
        public bool VoidQueue { get; set; }


        public void Enqueue(T item)
        {
            lock (lockObject)
            {
                queue.Enqueue(item);
                VoidQueue = false;
            }
        }


        public T Dequeue()
        {
            T item;
            if (queue.TryDequeue(out item))
            {
                //VoidQueue = false;
                return item;
            }
            else
            {
                VoidQueue = true;
                return default;
            }
            if(queue.IsEmpty)
                {
                VoidQueue = true;
            }
            return item;
        }

        public T[] loadqueue()
        {
            return queue.ToArray();
        }
        public bool IsNotEmpty()
        {
            return queue.Count!=0;
        }
    }
}