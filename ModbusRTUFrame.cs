using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AcbelAlarmNotification2026
{
    public class ModbusRTUFrame : INotifyPropertyChanged
    {
        public byte SlaveAddress { get; set; }
        private byte _functionCode;
        public byte FunctionCode
        {
            get => _functionCode;
            set
            {
                if (SetProperty(ref _functionCode, value))
                {
                    // FunctionCodeName depends on FunctionCode
                    OnPropertyChanged(nameof(FunctionCodeName));
                }
            }
        }
        public ModbusFunctionCode FunctionCodeName
        {
            get => (ModbusFunctionCode)FunctionCode;
            set => FunctionCode = (byte)value;
        }
        public ushort StartAddress { get; set; }
        public ushort DataNumber { get; set; }
        public ushort[]? Data { get; set; } = Array.Empty<ushort>();
        public bool[]? BoolData { get; set; } = Array.Empty<bool>();

        public bool HasResponse { get; set; } = false;
        public bool HasException { get; set; } = false;
        public bool HasTimeout { get; set; } = false;
        public bool IsRead { get; internal set; } = false;
        public bool IsWrite { get; internal set; } = false;

        public bool EmptyCommand { get; set; } = false;

        public bool FinalCommand { get; set; } = false;

        public ModbusRTUFrame()
        {
            SlaveAddress = 1;
            FunctionCode = 0x03; // Read Holding Registers
            StartAddress = 0;
            DataNumber = 1;
        }
        public ModbusRTUFrame(byte slaveAddress, byte functionCode, ushort startAddress, ushort dataNumber, ushort[] data, bool finalCommand = false, bool emptyCommand = false)
        {
            Set(slaveAddress, functionCode, startAddress, dataNumber, data, finalCommand: finalCommand, emptyCommand: emptyCommand);
        }

        public ModbusRTUFrame(byte slaveAddress, byte functionCode, ushort startAddress, ushort dataNumber, bool[] boolData, bool finalCommand = false, bool emptyCommand = false)
        {
            Set(slaveAddress, functionCode, startAddress, dataNumber, boolData, finalCommand: finalCommand, emptyCommand: emptyCommand);
        }

        public ModbusRTUFrame(ModbusRTUFrame frame)
        {
            this.Clone(frame);
        }

        public void Set(byte slaveAddress, byte functionCode, ushort startAddress, ushort dataNumber, ushort[]? data, bool hasResponse = false, bool hasException = false, bool finalCommand = false, bool emptyCommand = false)
        {
            SlaveAddress = slaveAddress;
            FunctionCode = functionCode;
            StartAddress = startAddress;
            DataNumber = dataNumber;
            HasResponse = hasResponse;
            HasException = hasException;
            FinalCommand = finalCommand;
            EmptyCommand = emptyCommand;
            if (data != null)
            {
                Data = new ushort[data.Length];
                Array.Copy(data, Data, data.Length);
            }
            else
                Data = null;

            // clear bool data when using ushort data
            BoolData = null;

            bool _read = false;
            if ((functionCode == 0x1) || (functionCode == 0x2) || (functionCode == 0x3) || (functionCode == 0x4)) _read = true;

            IsRead = _read;
            IsWrite = !_read;

        }
        public void Set(byte slaveAddress, byte functionCode, ushort startAddress, ushort dataNumber, bool[]? boolData, bool hasResponse = false, bool hasException = false, bool finalCommand = false, bool emptyCommand = false)
        {
            SlaveAddress = slaveAddress;
            FunctionCode = functionCode;
            StartAddress = startAddress;
            DataNumber = dataNumber;
            HasResponse = hasResponse;
            HasException = hasException;
            FinalCommand = finalCommand;
            EmptyCommand = emptyCommand;

            if (boolData != null)
            {
                BoolData = new bool[boolData.Length];
                Array.Copy(boolData, BoolData, boolData.Length);
            }
            else
                BoolData = null;

            // clear ushort data when using bool data
            Data = null;

            bool _read = false;
            if ((functionCode == 0x1) || (functionCode == 0x2) || (functionCode == 0x3) || (functionCode == 0x4)) _read = true;

            IsRead = _read;
            IsWrite = !_read;
        }

        public void Set(ushort[] data)
        {
            if (data != null)
            {
                Data = new ushort[data.Length];
                Array.Copy(data, Data, data.Length);
            }
            else
                Data = null;
        }

        public void Set(bool[] data)
        {
            if (data != null)
            {
                BoolData = new bool[data.Length];
                Array.Copy(data, BoolData, data.Length);
            }
            else
                BoolData = null;
        }

        public void Clone(ModbusRTUFrame frame)
        {
            Set(frame.SlaveAddress, frame.FunctionCode, frame.StartAddress, frame.DataNumber, frame.Data ?? new ushort[] { 0 }, frame.HasResponse, frame.HasException, frame.FinalCommand, frame.EmptyCommand);
            // copy bool data too
            if (frame.BoolData != null)
            {
                BoolData = new bool[frame.BoolData.Length];
                Array.Copy(frame.BoolData, BoolData, frame.BoolData.Length);
            }
            else
                BoolData = null;
        }

        public ModbusRTUFrame Clone()
        {
            return new ModbusRTUFrame(this);
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }
}
