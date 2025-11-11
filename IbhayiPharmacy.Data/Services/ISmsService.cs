using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.Services
{
    //public interface ISmsService
    //{
    //    void SendSms(string phoneNumber, string message);
    //}
    public interface ISmsService
    {
        Task SendSms(string phoneNumber, string message);
    }
}