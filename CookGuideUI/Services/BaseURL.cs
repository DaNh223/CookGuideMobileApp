using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.Services
{
    public partial class BaseURL
    {
        public string baseUrl = "http://localhost:5070/api";

        public BaseURL()
        {
            baseUrl = DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5070/api" : "http://localhost:5070/api";
        }
    }
}
