using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace StarRush
{
    public sealed partial class PolishProbe
    {
        IEnumerator Footwork()
        {
            Time.captureFramerate=60;
            int frame=0;
            using var csv=File.CreateText("feet.csv");
            csv.WriteLine("class,terrain,tick,vertical,slip,support,missing");
            for(int hero=0;hero<5;hero++) {
                yield return EnterClass(hero,hero%2,false,true);
                var steps=new GameObject("Four 138 mm treads");
                for(int j=0;j<4;j++) {
                    var t=GameObject.CreatePrimitive(PrimitiveType.Cube);
                    t.transform.SetParent(steps.transform);
                    t.transform.position=new Vector3(-18+j*.83f,(j+1)*.069f,-2);
                    t.transform.localScale=new Vector3(.83f,(j+1)*.138f,3);
                }
                Physics.SyncTransforms();
                Place();
                yield return Frames(16);
                for(int segment=0;segment<3;segment++) {
                    if(segment>0){
                        Destroy(steps);
                        if(segment==1)Place(-32,-22);else Place(-20,-2);
                        yield return Frames(20);
                    }
                    string region=segment==0?"step":segment==1?"ramp":"flat";
                    for(int i=0;i<180;i++) {
                        walk=segment==0;
                        axis=segment<2?F:i<30?F:i<60?(F+R).normalized:i<75?Vector2.zero:i<102?B:i<135?L:R;
                        if(segment==2 && i==104)jump=true;
                        yield return null;
                        var b=runner.body;
                        csv.WriteLine(FormattableString.Invariant($"{runner.Unit.Id},{region},{i},{b.FootError:F6},{b.Slip:F6},{b.Supports},{b.Unsupported}"));
                        if(segment==0 && i%3==0)Capture((frame++).ToString("D4")+".jpg",960,540);
                    }
                    walk=false;axis=Vector2.zero;
                }
                yield return Return();
            }
            LeagueRoster.Pick(0,0);
            Expect(frame==300,"Footwork frames "+frame);
        }
    }
}
