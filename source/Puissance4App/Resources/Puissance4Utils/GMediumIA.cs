using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace Puissance4App.Resources.Puissance4Utils
{
    [DataContract]
    internal class GMediumIA : MediumIA, IGraphicalPlayer
    {
        [DataMember]
        public string ImageName { get; set; }

        public GMediumIA()
        {
            ImageName = "homme.png";
        }

        public GMediumIA(string image)
        {
            ImageName = image;
        }
    }
}
