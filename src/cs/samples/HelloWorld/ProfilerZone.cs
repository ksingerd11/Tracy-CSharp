using System;
using Interop.Runtime;
using static Tracy.PInvoke;

public readonly struct ProfilerZone : IDisposable
{
    public readonly TracyCZoneCtx Context;

    public uint Id => Context.Data.id;

    public int Active => Context.Data.active;

    internal ProfilerZone(TracyCZoneCtx context)
    {
        Context = context;
    }

    public void EmitName(string name)
    {
        using var arena = new ArenaNativeAllocator(256);
        var namestr = Profiler.GetCString(name, arena, out ulong nameln);
        ___tracy_emit_zone_name(Context, namestr, nameln);
    }

    public void EmitColor(uint color)
    {
        ___tracy_emit_zone_color(Context, color);
    }

    public void EmitText(string text)
    {
        using var arena = new ArenaNativeAllocator(256);
        var textstr = Profiler.GetCString(text, arena, out ulong textln);
        ___tracy_emit_zone_text(Context, textstr, textln);
    }

    public void Dispose()
    {
        ___tracy_emit_zone_end(Context);
    }
}
