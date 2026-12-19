import os
import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch
plt.rcParams["font.family"]="DejaVu Sans"
P=["Użytkownik\n(przeglądarka)","EventsController","Event\n(model + atrybuty)","ImageFileUpload","Application-\nDbContext","SQL Server","Administrator\n(Moderation-\nController)"]
xs=[i*2.3 for i in range(len(P))]
msgs=[ (0,1,"POST /Events/Create (formularz + plakat + token CSRF)","s"),
 (1,1,"[Authorize] + [ValidateAntiForgeryToken]","self"),
 (1,2,"wiązanie modelu [Bind] i walidacja atrybutów","s"),
 (2,1,"ModelState + CheckEventData(ev)","r"),
 (1,3,"SendFile(poster, \"posters\") – typ pliku, sygnatura, nazwa GUID","s"),
 (3,1,"FileSendResult { Success, Name }","r"),
 (1,4,"ev.Status = Pending; ev.UserId = GetUserId(); _context.Add(ev)","s"),
 (4,5,"SaveChangesAsync() → INSERT INTO Events","s"),
 (5,4,"EventId","r"),
 (4,1,"zapisano","r"),
 (1,0,"302 → /Events/Details/{id} + TempData „czeka na akceptację”","r"),
 (6,4,"POST /Moderation/Approve/{id}: Status = Approved, ReviewedDate","s"),
 (4,5,"SaveChangesAsync() → UPDATE Events","s"),
 (5,4,"OK","r"),
 (4,6,"przekierowanie do kolejnego zgłoszenia (GoToNextPending)","r"),
]
H=len(msgs)*0.62+1.8
fig,ax=plt.subplots(figsize=(15,H)); ax.set_xlim(-1.2,xs[-1]+1.2); ax.set_ylim(-H+0.5,1.2); ax.axis("off")
for x,p in zip(xs,P):
    ax.add_patch(FancyBboxPatch((x-1.0,0.1),2.0,0.85,boxstyle="round,pad=0.02,rounding_size=0.12",fc="#1a3060",ec="#1a3060"))
    ax.text(x,0.52,p,ha="center",va="center",color="white",fontsize=9,fontweight="bold")
    ax.plot([x,x],[0.1,-H+0.7],ls=(0,(4,4)),color="#859ac7",lw=1.2)
y=-0.45
for a,b,t,k in msgs:
    if k=="self":
        x=xs[a]; ax.annotate("",xy=(x+0.05,y-0.25),xytext=(x+0.5,y-0.25),arrowprops=dict(arrowstyle="-|>",color="#c0561f"))
        ax.plot([x+0.05,x+0.5,x+0.5],[y,y,y-0.25],color="#c0561f"); ax.text(x+0.6,y-0.12,t,fontsize=8.5,va="center",color="#a34c21")
    else:
        ret=k=="r"; col="#465e94" if ret else "#1a3060"
        ax.annotate("",xy=(xs[b],y),xytext=(xs[a],y),arrowprops=dict(arrowstyle="-|>" if not ret else "->",color=col,lw=1.4,ls="--" if ret else "-"))
        ax.text((xs[a]+xs[b])/2,y+0.09,t,ha="center",va="bottom",fontsize=8.5,color="#1f2430",bbox=dict(fc="white",ec="none",pad=0.5))
    y-=0.62
sep=-0.45-0.62*10.55
ax.plot([-1.1,xs[-1]+1.1],[sep]*2,color="#c0561f",lw=1,ls=":")
ax.text(-1.1,sep-0.18,"moderacja (później)",fontsize=8.5,color="#a34c21")
plt.savefig(os.path.join(os.path.dirname(os.path.abspath(__file__)), "sequence.png"),dpi=150,bbox_inches="tight",facecolor="white")
