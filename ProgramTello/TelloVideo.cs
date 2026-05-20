using TelloLibrary;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;


namespace ProgramTello
{
    public class TelloVideo
    {
        private Tello _drone;
        public TelloVideo(Tello drone) 
        { 
            _drone = drone;
        }

        //------------------------------------------//
        //---------Gestion vidéo du Tello-----------//
        //------------------------------------------//

        CancellationTokenSource _cancelVideoSource;
        CancellationToken _cancelVideo;
        Task _videoTask;
        VideoCapture capture;

        public void cvVideoInit() 
        {
            capture = new VideoCapture();
        }

        // démarre le flux vidéo du drone
        public bool fluxVideoOn()
        {
            if (_drone.StreamOn() == Tello.Response.OK)
            {
                _cancelVideoSource = new CancellationTokenSource();
                _cancelVideo = _cancelVideoSource.Token;
                _videoTask = new Task(videoThread, _cancelVideo);
                _videoTask.Start();
                return true;
            }
            return false;
        }

        // arrete le flux vidéo du drone
        public bool fluxVideoOff()
        {
            if (_drone.StreamOff() == Tello.Response.OK)
            {
                _cancelVideoSource.Cancel();
                return true;
            }
            return false;
        }


        public void videoThread()
        {
            capture = new VideoCapture();

            VideoWriter encoder = null;
            String fileName = GetUniqueFileName("tello.avi");
            if (capture.Open("udp://0.0.0.0:11111"))
            {
                var sz = new Size(capture.FrameWidth, capture.FrameHeight);
                encoder = new VideoWriter(fileName, FourCC.MJPG, 15, sz);
                int seq = 0;
                using (Mat frame = new Mat())
                {
                    while (true)
                    {
                        try
                        {
                            if (capture.Read(frame))
                            {
                                // Ne fonctionne QUE dans le thread d'UI !!!!!
                                //Cv2.ImShow("Tello", frame);
                                //
                                //frame.SaveImage("img" + seq.ToString()+".jpg");
                                encoder.Write(frame);
                                seq++;
                            }
                            //
                            if (_cancelVideo.IsCancellationRequested)
                            {
                                _cancelVideo.ThrowIfCancellationRequested();
                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("Erreur " + e.Message);
                            break;
                        }

                    }
                }

            }
            encoder?.Release();
            capture.Release();
        }

        private static string GetUniqueFileName(string v)
        {
            String fileName = Path.GetFileNameWithoutExtension(v);
            String ext = Path.GetExtension(v);
            int max = 0;
            //
            var files = Directory.EnumerateFiles(System.AppContext.BaseDirectory, fileName + "*" + ext);
            //
            foreach (var file in files)
            {
                String fileInfo = Path.GetFileNameWithoutExtension(file);
                fileInfo = fileInfo.Substring(fileName.Length);
                int number = 0;
                if (int.TryParse(fileInfo, out number))
                    max = Math.Max(max, number);
            }
            max++;
            return fileName + max.ToString("D4") + ext;
        }

    }
}
