using lb1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Readers
{
    public class NetworkStreamReader : IDataReader
    {
        private readonly Stream _stream;

        public NetworkStreamReader(Stream stream)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        }

        public string ReadContent()
        {
            if (_stream.CanSeek)
            {
                _stream.Position = 0;
            }

            using var reader = new StreamReader(_stream, Encoding.UTF8, leaveOpen: true);
            return reader.ReadToEnd();
        }
    }
}
