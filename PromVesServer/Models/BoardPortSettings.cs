using PromVesServer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromVesServerCovdor.Models
{
    public class BoardPortSettings
    {
        public List<SerialPortSettingsModel> SerialPorts { get; set; } = [];
    }
}
