using PromVesServer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromVesServerCovdor.Models
{
    public class ScalePortSettings
    {
        public List<SerialPortSettingsModel> SerialPorts { get; set; } = [];
    }
}
