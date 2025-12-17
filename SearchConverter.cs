namespace ImageConvert
{
    public class SearchConverter
    {
        private CircularBuffer<ScaleClass> scalesQueue;
        private CircularBuffer<ResultClass> resultQueue;
        private CircularBuffer<ImageClass> imageQueue;

        public SearchConverter(CircularBuffer<ScaleClass>  scalesQueue, CircularBuffer<ImageClass> imageQueue, CircularBuffer<ResultClass>  resultQueue)
        {
            this.scalesQueue = scalesQueue;
            this.resultQueue = resultQueue;
            this.imageQueue = imageQueue;
        }

        public void Start()
        {
            while (true)
            {
                // Get data from ScalesCircularBuffer
                var scaleItem = scalesQueue.Dequeue();

                if (scaleItem == null) break;

                // Check for existence in ImagesCircularBuffer by LaneNumber and Time
                foreach (var imageItem in imageQueue.loadqueue())
                {
                    if (imageItem.LaneNumber == scaleItem.LaneNumber &&
                        DateTime.Compare(imageItem.Time, scaleItem.Time) == 0)
                    {
                        var minTime = scaleItem.Time + TimeSpan.FromSeconds(ScalesConfig.Instance.Length / scaleItem.Speed) - ScalesConfig.Instance.Inaccuracy;
                        var maxTime = scaleItem.Time + TimeSpan.FromSeconds(ScalesConfig.Instance.Length / scaleItem.Speed) + ScalesConfig.Instance.Inaccuracy;

                        if (minTime > imageItem.Time && imageItem.Time < maxTime)
                        {
                            // Match found, process further
                        }
                    }
                }

                ///Task.Delay(1000).Wait();
            }
        }

        public void EnqueueResult(ScaleClass  scales, ImageClass image)
        {
            resultQueue.Enqueue(new ResultClass
            {
                ID = scales.ID,
                Time = scales.Time,
                Speed = scales.ID,
                Height = scales.ID,
                image = image.image,
                LaneNumber = scales.ID
            });
        }
    }
}