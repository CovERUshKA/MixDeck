using System.Windows;
using System.Windows.Media;

namespace MixDeck;

public sealed class CoverArt : FrameworkElement
{
    static Color C(string code) => (Color)ColorConverter.ConvertFromString("#"+code);
    static Brush B(string code) => new SolidColorBrush(C(code));
    int theme;
    public void Select(int seed)
    {
        theme=(int)((uint)seed % 5);
        InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        dc.PushTransform(new ScaleTransform(ActualWidth/172, ActualHeight/172));
        var palettes = new[] {
            new[]{"113C47","37BB9E","BBF4B9","73FFD7"},
            new[]{"35205A","8961CA","F2CEFF","B9A2FF"},
            new[]{"782F44","E66554","FFD39C","FF9C81"},
            new[]{"252F70","407DD0","91E0EE","7DD9FA"},
            new[]{"422045","B64675","FFD2BE","FBA6DB"}
        };
        var p=palettes[theme];
        var box=new Rect(0,0,172,172);
        dc.PushClip(new RectangleGeometry(box,11,11));
        var bg = new LinearGradientBrush(C(p[0]),C(p[2]),64);
        bg.GradientStops.Add(new GradientStop(C(p[1]),.6));
        dc.DrawRectangle(bg,null,box);
        var pen=new Pen(B("51FFFFFF"),.75);
        for(int i=0;i<27;i++)
        {
            var g=new StreamGeometry();
            using(var ctx=g.Open())
            {
                ctx.BeginFigure(new Point(-20,17+i*4.8),false,false);
                ctx.BezierTo(new Point(34,-27+i*8),new Point(76,144-i*3.1),new Point(194,23+i*4.3),true,true);
            }
            dc.DrawGeometry(null,pen,g);
        }
        var c=new Point(91,86);
        var disk=new LinearGradientBrush(C("09141D"),C("101523"),42);
        foreach(var (v,o) in new[]{("17242F",.19),("3D4F5C",.35),("131C28",.48),("080E19",.62),("293645",.84)})
            disk.GradientStops.Add(new GradientStop(C(v),o));
        dc.DrawEllipse(B("37142632"),null,new Point(91,92),65,65);
        dc.DrawEllipse(disk,new Pen(B("6BFFFFFF"),1.1),c,65,65);
        for(int i=0;i<19;++i)
            dc.DrawEllipse(null,new Pen(B(i%4==0?"55111724":"32C3D0DD"),.6),c,28+i*1.9,28+i*1.9);
        dc.DrawEllipse(B("0B1016"),null,c,26,26);
        dc.DrawEllipse(new LinearGradientBrush(C(p[2]),C(p[1]),55),null,c,23,23);
        dc.DrawEllipse(null,new Pen(B(p[0]),.6),c,19.5,19.5);
        dc.DrawEllipse(B("151C28"),null,c,4,4);
        var arm=new Pen(B("E9F2EC"),4){StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round};
        dc.DrawEllipse(B("152538"),new Pen(B("B3FFFFFF"),1.1),new Point(154,22),8,8);
        dc.DrawLine(arm,new Point(154,22),new Point(154,87));
        dc.DrawLine(arm,new Point(154,87),new Point(132,124));
        dc.DrawLine(new Pen(B("F8FAFB"),10),new Point(136,117),new Point(129,129));
        var eq=new Pen(B(p[0]),2.8){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
        int j=0;
        foreach(var n in new[]{2,6,9,5,2})
        {
            int x=13+(j++*5);
            dc.DrawLine(eq,new Point(x,152-n),new Point(x,152+n));
        }
        dc.Pop(); dc.Pop();
    }
}

public sealed class LevelMeter : FrameworkElement
{
    private double value;
    private static Brush Ink(byte a,byte b,byte c)
    {
        var brush = new SolidColorBrush(Color.FromRgb(a,b,c));
        brush.Freeze();
        return brush;
    }
    static readonly Brush Off=Ink(53,61,75), On=Ink(89,227,176), High=Ink(241,201,125), Hot=Ink(246,131,117);
    public void Update(double current)
    {
        var next = Math.Max(value*.82,Math.Clamp(current,0,1));
        if(!double.IsFinite(next) || next<.002) next=0;
        if(next==value) return;
        value=next;
        InvalidateVisual();
    }
    protected override void OnRender(DrawingContext dc)
    {
        int count=36;
        double w=ActualWidth/count;
        for(int i=0;i<count;++i)
            dc.DrawRoundedRectangle(i>=Math.Sqrt(value)*count?Off:i<26?On:i<33?High:Hot,null,new Rect(i*w,0,Math.Max(1,w-2),ActualHeight),1.2,1.2);
    }
}
