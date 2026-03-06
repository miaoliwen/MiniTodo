using System.Runtime.Serialization;

namespace MiniTodo.Models
{
    [DataContract]
    public class AppSettings
    {
        public AppSettings()
        {
            CardsVisible = true;
            ShowCompleted = false;
            CardLeft = -1;
            CardTop = 120;
            CardWidth = 340;
            CardHeight = 560;
            KeepOnTop = true;
        }

        [DataMember]
        public bool CardsVisible { get; set; }

        [DataMember]
        public bool ShowCompleted { get; set; }

        [DataMember]
        public double CardLeft { get; set; }

        [DataMember]
        public double CardTop { get; set; }

        [DataMember]
        public double CardWidth { get; set; }

        [DataMember]
        public double CardHeight { get; set; }

        [DataMember]
        public bool KeepOnTop { get; set; }
    }
}
