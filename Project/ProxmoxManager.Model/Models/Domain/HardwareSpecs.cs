namespace ProxmoxManager.Model.Models.Domain;

public class HardwareSpecs
{
    public int Id { get; private set; }
    public string CpuModel { get; private set; }
    public int TotalCores { get; private set; }
    public int TotalThreads { get; private set; }
    public double CpuFrequencyMhz { get; private set; }
    public int TotalRamMb { get; private set; }
    public string KernelVersion { get; private set; }
    public long UptimeSeconds { get; private set; }

    public HardwareSpecs()
    {
        CpuModel = string.Empty;
        KernelVersion = string.Empty;
    }
    
    public void UpdateHardwareSpecs(string cpuModel,int cores,int threads,int ramMb,double cpuFrequencyMhz)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cpuModel);
        if(cores <= 0 ) throw new ArgumentOutOfRangeException(nameof(cores));
        if(threads < cores) throw new ArgumentOutOfRangeException(nameof(threads));
        if(ramMb <= 0) throw new ArgumentOutOfRangeException(nameof(ramMb));
        if (cpuFrequencyMhz <= 0) throw new ArgumentOutOfRangeException(nameof(cpuFrequencyMhz));
        
        this.CpuModel = cpuModel;
        this.TotalCores = cores;
        this.TotalThreads = threads;
        this.TotalRamMb = ramMb;
        this.CpuFrequencyMhz = cpuFrequencyMhz;
    }
    public void UpdateSystemInfo(string kernelVersion,long uptimeSeconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kernelVersion);
        this.KernelVersion = kernelVersion;
        this.UptimeSeconds = uptimeSeconds;
    }
}