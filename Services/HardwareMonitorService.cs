
using LibreHardwareMonitor.Hardware;

namespace MiniHardwareMonitor.Services;

public sealed class HardwareMonitorService : IDisposable
{
    private readonly Computer _computer;
    
    public HardwareMonitorService()
    {
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true
        };

        _computer.Open();
    }

    public void Update()
    {
        foreach (var hardware in _computer.Hardware)
        {
            UpdateHardware(hardware);
        }
    }

    private static void UpdateHardware(IHardware hardware)
    {
        hardware.Update();

        foreach (var sensor in hardware.Sensors)
        {
            if (sensor.Value is not float value)
                continue;

            System.Diagnostics.Debug.WriteLine(
                $"{hardware.Name} | " +
                $"{sensor.SensorType} | " +
                $"{sensor.Name}: {value:F1}"
            );
        }

        foreach (var subHardware in hardware.SubHardware)
        {
            UpdateHardware(subHardware);
        }
    }

    public void Dispose()
    {
        _computer.Close();
    }
}
