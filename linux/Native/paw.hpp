#pragma once

#include <gtk/gtk.h>
#include <gdk/gdkx.h>
#include <gdk/gdkwayland.h>
#include <json-c/json.h>
#include <algorithm>
#include <array>
#include <cstdint>
#include <cmath>
#include <cstring>
#include <memory>
#include <string>
#include <vector>

namespace paw {
using std::string;
using std::to_string;
using std::array;
using std::max;
using std::min;
using std::clamp;

// Layout shared with the scene renderer in macos/Engine/Simulation.cs.
struct Tick {
    double width,height,scale,x,y,dt,pin_x,pin_y;
    int kind,id,size,spot,flags,buttons,scroll,action,toy,volume;
    int display,left,top,foreground;
};
struct Plane {
    unsigned char* pixels;
    double left,top,width,height;
    int w,h,stride;
};
struct Frame {
    Plane front,back;
    double alpha;
    int sounds,rest,holding,samples,sample_tenths,sample_state;
};
using Step = int (*)(const Tick*,Frame*);
static_assert(sizeof(Tick)==120 && sizeof(Plane)==56 && sizeof(Frame)==144);
enum Flag { Stage=1, Reset=2, Inside=4, Grab=8, ToyPlay=16,
            Drag=32, Reduced=64, NoPointer=128, MenuOpen=256, LeftHeld=512,
            DistanceBit=1024, SampleSpace=4096 };
enum Kind { Cats, Bubu, Balls, Duo };
constexpr int count[]={15,23,16,1};
constexpr int panda=12, cameo=13, huang=14;
inline double now() { return g_get_monotonic_time()/1e6; }
inline bool env(const char* name) { auto v=g_getenv(name); return v && *v; }
inline string take(gchar *s) { string r=s?s:"";g_free(s);return r; }
inline json_object* get(json_object* obj,const char* key) { return json_object_object_get(obj,key); }
inline json_object* at(json_object* arr,int i) { return json_object_array_get_idx(arr,i); }
inline const char* str(json_object* s) { return s ? json_object_get_string(s) : ""; }

struct Pick {
    int kind=0,index=0,size=1,spot=-1,monitor=-1;
    double x=.74,y=.72;
    int choice() const { return spot==-2 ? 6 : spot+1; }
    void choose_spot(int mode) { spot=mode==6 ? -2 : mode-1; }
    int art() const { return kind==Bubu && index>=2 ? index+2 : kind==Balls ? index+25 : index; }
    bool operator==(const Pick& r) const {
        return kind==r.kind && index==r.index && size==r.size && spot==r.spot &&
            monitor==r.monitor && x==r.x && y==r.y;
    }
};
struct Settings {
    string dir;
    // First launch starts on Huang Wuyi (coat 14), small size.
    array<Pick,4> slots{{{Cats,huang,0},{Bubu},{Balls,15},{Duo}}};
    Pick previous;
    array<int,4> gain{{35,35,35,35}};
    int active=0,lang=2,toy=0,distance=0;
    bool reduced=false,find_space=false;
    bool has_previous=false,muted=false,paused=false,trail=true,play=true,yarn=true,windowed=false;
    const Pick& current() const { return slots[active]; }
    void choose(Pick p);
    void load(string directory);
    bool save() const;
};
struct Resources {
    string root;
    json_object* catalog=nullptr;
    std::vector<GdkPixbuf*> thumbs[3];
    GdkPixbuf *toys[7]{},*icon=nullptr;
    ~Resources();
    bool init(string dir,Settings &s);
    GdkPixbuf* thumb(Pick p) const { return p.kind==Duo?nullptr:thumbs[p.kind][p.index]; }
    bool custom(const string& path, const string& save_to={});
};
class Sound {
    struct Impl;
    std::unique_ptr<Impl> impl;
public:
    Sound();
    ~Sound();
    bool init(Resources& art);
    void play(int bits,int gain);
    void stop();
    int requests() const;
    int written() const;
};
struct Point { double x=0,y=0; };
struct Studio;
struct Desktop;
struct App {
    Step step;
    GtkApplication *application=nullptr;
    Settings prefs;
    Resources res;
    Sound audio;
    Studio *ui=nullptr;
    Desktop *desk=nullptr;
    GtkWidget *tray_menu=nullptr;
    GtkStatusIcon *tray=nullptr;
    GObject *indicator=nullptr;
    bool started=false,testing=false,failed=false,menu_open=false,has_hotkey=false;
    bool preview=false,inside=false,reset=true,drag=false,save_error=false;
    int pressed=0,wheel=0,action=0,held=0,down=0,frames=0,last_monitor=-1;
    double last=0,last_wheel=0;
    Point pointer{},anchor{},old{};
    Frame picture{};
    Tick request{};
    Pick draft;
    guint tick_id=0,save_id=0;
    string mode,qa;
    const char* word(const char* key,int index=-1) const;
    const char* local(const char* cn,const char* tw,const char* en,const char* jp,const char* kr) const {
        const char* a[]={cn,tw,en,jp,kr}; return a[prefs.lang];
    }
    const char* name(Pick p) const;
    void change();
    void save();
    void restart();
    void react(int buttons,int scroll);
    bool advance(bool force=false);
    void open();
    void close(bool apply=false);
    void pause(bool pause);
    void mute();
    void back();
    void quit();
    void menu();
    void install_tray();
    int command(GApplicationCommandLine* line,const string& cmd);
    bool init();
    void dispose();
    void smoke();
};
using Handler=void(*)(App&);
struct Studio {
    App &a;
    GtkWidget *win=nullptr,*root=nullptr,*canvas=nullptr,*badge=nullptr,*title=nullptr,*subtitle=nullptr;
    GtkWidget *gain=nullptr,*percent=nullptr,*content=nullptr,*tabs=nullptr,*sizes=nullptr,*main_button=nullptr;
    GtkWidget *mini=nullptr,*mini_canvas=nullptr,*mute_box=nullptr,*pause_text=nullptr,*backend=nullptr;
    int page=0;
    array<Pick,4> drafts;
    explicit Studio(App& host):a(host){}
    void build();
    void view();
    void select(int kind,int index);
    void pick(Pick p);
    void partners(GtkWidget* box);
    void actions(GtkWidget* box);
    void toys(GtkWidget* box);
    void settings(GtkWidget* box);
    void pose(int action);
    void title_text();
    void refresh_volume();
    void events(GtkWidget* canvas);
    void import_toy();
    void show_mini();
    void clear();
    void draw(GtkWidget* area,cairo_t* cr,bool mini);
};
struct Desktop {
    App &a;
    explicit Desktop(App& host):a(host){}
    bool x11=false,wayland=false,layer=false,raw=false,bridge=false,watching=false;
    bool pointer_valid=false;
    int focus_id=0;
    double next_focus=0;
    GtkWidget* planes[3]{};
    GtkWidget* sheet=nullptr;
    GdkMonitor* monitor=nullptr;
    GdkRectangle bounds{};
    int scale=1,bridge_mask=0;
    unsigned bridge_updates=0;
    double prev_time=0,bridge_time=0;
    Point pos{},bridge_pos{},toy_pos{};
    int toy=0;
    std::vector<Point> trail;
    guint bridge_id=0,bus_name=0;
    GDBusNodeInfo *iface=nullptr;
    Display* xd=nullptr;
    Window root=0;
    int xi=-1,key=0;
    guint x_source=0;
    GdkMonitor* mapped_monitor=nullptr;
    double raised=0;
    GdkRectangle damage[3]{};
    Point toy_origin{};
    int toy_width=0,toy_height=0;
    bool init();
    void clear();
    void hide();
    void track(bool enable);
    bool mini() const {return a.prefs.windowed || (!x11 && !layer);}
    bool can_sample() const {return x11 && !wayland && !mini();}
    bool follow() const {return !wayland || bridge;}
    bool sample(Pick p,Point& local,int& down,int& display);
    void present();
    void paint(cairo_t* cr,int part);
    void paint_toy(cairo_t* cr,Point origin);
    void accessory(Point p,int id);
    void input_x11();
    void pump_x11();
    void release_x11();
    void signal(const char* data);
    void describe();
};
void image(cairo_t* cr,GdkPixbuf* b,double x,double y,double size);
void blit(cairo_t* cr,const Plane& p,double x,double y,double alpha);
void style();
void preferred_backend();
}
