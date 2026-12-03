using System;

namespace Lesson15.Models
{
    internal struct CardStruct
    {
        public Guid CardNumber { get; set; } = Guid.NewGuid();

        public CardStruct() { }
    }
}
