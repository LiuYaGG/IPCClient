using IPC.Plc.Communication.Core;
using IPC.Plc.Communication.Infrastructure;
using IPC.Plc.Drivers;
using static IPC.Plc.Communication.Core.PlcDataType;

namespace IPCClient;

internal sealed class DeviceFamily(string name, DeviceSession[] devices)
{
    internal string Name => name;
    internal DeviceSession[] Devices => devices;
}

internal static class DeviceCatalog
{
    // 按驱动标识分组。驱动名称、参数、能力及插件地址示例均来自当前安装的包。
    private static readonly (string Name, string Ids)[] Groups =
    [
        ("虚拟 PLC", "virtual-plc"),
        ("西门子", "siemens-s7"),
        ("三菱", "mitsubishi-mc mitsubishi-mc-1e mitsubishi-serial mitsubishi-ql-serial"),
        ("Modbus", "modbus-tcp modbus-udp modbus-rtu modbus-ascii"),
        ("欧姆龙", "omron-fins"),
        ("罗克韦尔", "rockwell-cip rockwell-pccc ethernet-ip"),
        ("倍福", "beckhoff-ads"),
        ("国产 PLC", "inovance-easy xinje-internal wecon-lx6-identity delta-cip-registers fatek-facon vigor-vs"),
        ("其他 PLC", "keyence-kv panasonic-mewtocol panasonic-mewtocol-dat panasonic-fp7 fuji-sph ge-srtp ge-egd ls-xgt cimon-hmi toyopuc-computerlink yaskawa-memobus yokogawa-fam3"),
        ("机器人", "abb-rws1 abb-rws2 fanuc-hmi kuka-c3 kuka-ethernetkrl kuka-varproxy ur-rtde jaka-status dobot-dashboard dobot-feedback dobot-feedback-v3 yaskawa-hses"),
        ("工业互联", "opc-ua opc-da mqtt-southbound bacnet-ip snmp dnp3 canopen profinet-cifx-input ethercat-coe"),
        ("仪表与驱动", "dlt645-2007 cjt188-2004 cjt188-2018 azbil-cpl rkc-com-me2 invt-gd350-explicit invt-gd350-input"),
        ("生产设备", "fanuc-focas2 mtconnect atlas-openprotocol secs-gem ipc-cfx hermes-supervisory scpi-socket")
    ];

    internal static DeviceFamily[] Load()
    {
        // SDK 要到首次 StartAsync 才注册扩展驱动，手动测试和配置校验需要提前注册。
        foreach (var driver in DriverCatalog.CreateAll())
            PlcDriverPluginRegistry.RegisterBuiltIn(driver);
        var remaining = PlcDriverPluginRegistry.GetRegisteredDrivers()
            .ToDictionary(x => x.DriverId.Split('.').Last(), StringComparer.OrdinalIgnoreCase);
        var result = new List<DeviceFamily>();
        foreach (var (name, ids) in Groups)
        {
            List<DeviceSession> devices = [];
            foreach (var id in ids.Split(' '))
                if (remaining.Remove(id, out var driver))
                    devices.Add(new DeviceSession(driver));
            if (devices.Count > 0) result.Add(new DeviceFamily(name, [..devices]));
        }
        if (remaining.Count > 0)
            result.Add(new DeviceFamily("其他", remaining.Values.Select(x => new DeviceSession(x)).ToArray()));
        return result.ToArray();
    }

    internal static string Title(PlcDriverPluginInfo driver) => driver.DriverId switch
    {
        "builtin.virtual-plc" => "Virtual PLC · 本机模拟",
        "legacy.mitsubishi-mc" => "Mitsubishi MC 3E / 4E",
        "legacy.rockwell-cip" => "Rockwell CIP / Logix",
        "native.keyence-kv" => "基恩士 · KV Host Link",
        "native.inovance-easy" => "汇川 · Easy Ethernet",
        "native.xinje-internal" => "信捷 · XD/XL Internal",
        "native.wecon-lx6-identity" => "维控 · CIP Identity",
        "native.delta-cip-registers" => "台达 · AH/AS CIP",
        "native.fatek-facon" => "永宏 · FACON",
        "native.vigor-vs" => "丰炜 · VS Computer Link",
        "native.panasonic-fp7" => "松下 · FP7 MEWTOCOL7 (只读)",
        "native.panasonic-mewtocol" => "松下 · MEWTOCOL-COM",
        "native.panasonic-mewtocol-dat" => "松下 · MEWTOCOL-DAT",
        _ => driver.DisplayName.Replace("Built-in ", "")
    };

    private static readonly PlcDataType[] Ordered =
    [
        Bool, PlcDataType.Byte, UInt8, Int8, PlcDataType.Int16, PlcDataType.UInt16, PlcDataType.Int32, PlcDataType.UInt32, PlcDataType.Int64, PlcDataType.UInt64, Float, PlcDataType.Double, PlcDataType.String,
        BoolArray, ByteArray, UInt8Array, Int8Array, Int16Array, UInt16Array, Int32Array, UInt32Array,
        Int64Array, UInt64Array, FloatArray, DoubleArray, Coil, CoilArray, DiscreteInput, DiscreteInputArray
    ];

    internal static PlcDataType[] Types(PlcDriverPluginInfo driver)
    {
        if (driver.TagAddressExamples.Count != 0)
            return [.. Ordered.Where(driver.TagAddressExamples.ContainsKey)];
        var p = driver.Protocol;
        if (p == "VirtualPlc") return Ordered;
        bool modbus = p.StartsWith("Modbus");
        bool cip = p is "RockwellCip" or "EtherNetIp" or "BeckhoffAds" or "CanOpen";
        bool meter = p is "Dlt6452007" or "Cjt1882004" or "Cjt1882018";
        bool arrays = cip || modbus || p.StartsWith("Mitsubishi") ||
                      p is "OmronFins" or "OpcDa" or "OpcUa" or "SiemensS7" or "MqttClient";
        return [.. Ordered.Where(type => type switch
        {
            Coil or CoilArray or DiscreteInput or DiscreteInputArray => modbus,
            PlcDataType.Byte or ByteArray => p is "SiemensS7" or "RockwellCip" or "EtherNetIp" or "BeckhoffAds" or "OpcUa",
            UInt8Array => cip || p is "SiemensS7" or "OpcUa" or "MqttClient",
            UInt8 => cip || p is "SiemensS7" or "OpcUa" or "MqttClient" or "Snmp" or "Dnp3",
            Int8 => cip || p is "Snmp" or "MqttClient" or "Dnp3",
            Int8Array => cip,
            PlcDataType.Int64 or PlcDataType.UInt64 => arrays || p is "BacnetIp" or "Snmp" or "Dnp3",
            Bool => !meter,
            PlcDataType.Double => p != "RockwellPccc",
            PlcDataType.String => p != "Dnp3",
            _ => arrays || !type.ToString().EndsWith("Array")
        })];
    }

    internal static string Example(PlcDriverPluginInfo driver, PlcDataType type)
    {
        if (driver.TagAddressExamples.TryGetValue(type, out var sample)) return sample;
        bool bit = type is Bool or BoolArray;
        return driver.Protocol switch
        {
            "SiemensS7" => type switch
            {
                Bool or BoolArray => "DB1.DBX0.0",
                PlcDataType.Byte or ByteArray or UInt8 or UInt8Array or PlcDataType.String => "DB1.DBB0",
                PlcDataType.Int16 or PlcDataType.UInt16 or Int16Array or UInt16Array => "DB1.DBW0",
                _ => "DB1.DBD0"
            },
            "RockwellCip" => "Program:MainProgram.Speed",
            "RockwellPccc" => type == PlcDataType.String ? "ST9:0" : bit ? "B3:0/1" : "N7:0",
            "EtherNetIp" => "@0x01/1/7",
            "OmronFins" => bit ? "CIO100.00" : "D100",
            "BeckhoffAds" => "MAIN.Counter",
            "OpcDa" => "Random.Int4",
            "OpcUa" => "ns=2;s=Channel.Device.Tag",
            "MqttClient" => "line1/speed",
            "Snmp" => "1.3.6.1.2.1.1.3.0",
            "Dnp3" => bit ? "Binary:0" : "Analog:0",
            "CanOpen" => "1:0x6041:0",
            "BacnetIp" => bit ? "binaryInput:1" : "analogInput:1",
            "Dlt6452007" => "DLT645:000000000001:00010000",
            "Cjt1882004" or "Cjt1882018" => "CJ188:12345678901234:901F",
            "ModbusTcp" or "ModbusUdp" or "ModbusRtu" or "ModbusAscii" => type switch
            {
                Coil or CoilArray => "00001",
                DiscreteInput or DiscreteInputArray => "10001",
                _ => "40001"
            },
            _ => bit ? "M0" : "D0"
        };
    }
}
