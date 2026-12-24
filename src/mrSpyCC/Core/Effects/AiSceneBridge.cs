using System;
using System.Collections.Generic;
using mrSpyCC.Core.Engine;
namespace mrSpyCC.Core.Effects;
internal static class AiSceneBridge
{
    // Standalone lightweight color processing; no Python/CLIP/JSON dependency.
    public static ColorRgb Apply(ColorRgb c, string mode)
    {
        double r=c.R,g=c.G,b=c.B;
        double peak=Math.Max(r,Math.Max(g,b));
        if(peak<7) return c;
        double low=Math.Min(r,Math.Min(g,b));
        double chroma=peak-low;
        if(chroma<1) return c;
        double cap=mode=="Lite"?0.30:mode=="Advanced"?0.50:0.42;
        double strength=cap*Math.Clamp((peak-7)/48.0,0,1)*Math.Clamp(chroma/25.0,0,1);
        double newLow=low*(1-strength);
        double range=peak-newLow;
        return new ColorRgb((byte)Math.Clamp(Math.Round(newLow+(r-low)*range/chroma),0,255),
                            (byte)Math.Clamp(Math.Round(newLow+(g-low)*range/chroma),0,255),
                            (byte)Math.Clamp(Math.Round(newLow+(b-low)*range/chroma),0,255));
    }
    public static ColorRgb BlendRegion(IReadOnlyList<ColorRgb> colors,int index,string mode)
    {
        if(index<0||index>=colors.Count)return new ColorRgb(0,0,0);
        var local=colors[index];
        double sr=0,sg=0,sb=0;
        foreach(var c in colors){sr+=c.R;sg+=c.G;sb+=c.B;}
        double n=colors.Count;
        double mix=mode=="Lite"?0.22:mode=="Advanced"?0.35:0.40;
        double r=local.R*(1-mix)+(sr/n)*mix;
        double g=local.G*(1-mix)+(sg/n)*mix;
        double b=local.B*(1-mix)+(sb/n)*mix;
        double limit=Math.Max(local.R,Math.Max(local.G,local.B));
        double peak=Math.Max(r,Math.Max(g,b));
        if(peak>limit&&peak>0){double k=limit/peak;r*=k;g*=k;b*=k;}
        return Apply(new ColorRgb((byte)Math.Clamp(Math.Round(r),0,255),
                                  (byte)Math.Clamp(Math.Round(g),0,255),
                                  (byte)Math.Clamp(Math.Round(b),0,255)),mode);
    }
}