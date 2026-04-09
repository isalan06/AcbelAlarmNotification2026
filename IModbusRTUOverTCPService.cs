using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcbelAlarmNotification2026
{
    public interface IModbusRTUOverTCPService
    {
        string Ip { get; set; }
        int Port { get; set; }

        bool IsConnected { get; }

        bool Connect();
        bool Disconnect();

        // Asynchronous counterparts
        Task<bool> ConnectAsync();
        Task<bool> DisconnectAsync();

        ModbusRTUFrame ExecuteFrame { get; set; }

        bool Execute();

        // Asynchronous execute that accepts a frame and returns the resulting frame (or null on failure)
        Task<ModbusRTUFrame?> ExecuteAsync(ModbusRTUFrame? frame);
    }
}
