#include "paw.hpp"
#include <glib/gstdio.h>

namespace paw {
namespace {
int integer(GKeyFile* k,const char* group,const char* name,int lo,int hi,int fallback) {
    GError* error=nullptr;
    int n=g_key_file_get_integer(k,group,name,&error);
    bool ok=!error && n>=lo && n<=hi;
    g_clear_error(&error);
    return ok?n:fallback;
}
Pick load_pick(GKeyFile *k,int kind,const char* section) {
    Pick p{kind};
    p.index=integer(k,section,"index",0,count[kind]-1,kind==Balls?15:kind==Cats?huang:0);
    p.size=integer(k,section,"size",0,2,kind==Cats?0:1);
    p.spot=integer(k,section,"spot",-2,4,-1);
    p.monitor=integer(k,section,"display",-1,127,-1);
    p.x=integer(k,section,"x",0,10000,7400)*.0001;
    p.y=integer(k,section,"y",0,10000,7200)*.0001;
    return p;
}
void save_pick(GKeyFile* k,const char* section,const Pick& p) {
    g_key_file_set_integer(k,section,"kind",p.kind);
    g_key_file_set_integer(k,section,"index",p.index);
    g_key_file_set_integer(k,section,"size",p.size);
    g_key_file_set_integer(k,section,"spot",p.spot);
    g_key_file_set_integer(k,section,"display",p.monitor);
    g_key_file_set_integer(k,section,"x",int(std::round(p.x*1e4)));
    g_key_file_set_integer(k,section,"y",int(std::round(p.y*1e4)));
}
const char* keys[]={"pets","bubu","balls","duo"};
int locale_id() {
    for (auto p=g_get_language_names(); *p; ++p) {
        if(g_str_has_prefix(*p,"zh")) return strstr(*p,"TW")||strstr(*p,"HK")||strstr(*p,"Hant")||strstr(*p,"MO") ? 1 : 0;
        if(g_str_has_prefix(*p,"ja")) return 3;
        if(g_str_has_prefix(*p,"ko")) return 4;
        if(g_str_has_prefix(*p,"en")) return 2;
    }
    return 2;
}
GdkPixbuf* png(const string& path,int side) {
    return gdk_pixbuf_new_from_file_at_scale(path.c_str(),side,side,TRUE,nullptr);
}
}

void Settings::choose(Pick p) {
    if(current()==p)return;
    previous=current(); has_previous=true;
    active=p.kind; slots[active]=p;
}
void Settings::load(string directory) {
    dir=directory;
    GKeyFile* file=g_key_file_new();
    g_key_file_load_from_file(file,(dir+"/settings.ini").c_str(),G_KEY_FILE_NONE,nullptr);
    active=integer(file,"studio","active",0,3,0);
    lang=integer(file,"studio","language",0,4,locale_id());
    toy=integer(file,"studio","toy",0,6,0);
    distance=integer(file,"studio","distance",0,2,0);
    reduced=integer(file,"studio","reduced",0,1,0);
    find_space=integer(file,"studio","find_space",0,1,0);
    muted=integer(file,"studio","muted",0,1,0);
    paused=integer(file,"studio","paused",0,1,0);
    trail=integer(file,"studio","trail",0,1,1);
    play=integer(file,"studio","reaction",0,1,1);
    yarn=integer(file,"studio","yarn",0,1,1);
    windowed=integer(file,"studio","windowed",0,1,0);
    for(int k=0;k<4;k++){
        slots[k]=load_pick(file,k,keys[k]);
        gain[k]=integer(file,keys[k],"volume",0,100,35);
    }
    int last=integer(file,"previous","kind",0,3,-1);
    has_previous=last>=0;
    if(has_previous) previous=load_pick(file,last,"previous");
    g_key_file_unref(file);
}
bool Settings::save() const {
    if(dir.empty() || g_mkdir_with_parents(dir.c_str(),0700))return false;
    GKeyFile* file=g_key_file_new();
    auto set=[&](const char* key,int n){ g_key_file_set_integer(file,"studio",key,n); };
    set("active",active);set("language",lang);set("toy",toy);set("muted",muted);
    set("distance",distance);set("reduced",reduced);set("find_space",find_space);
    set("paused",paused);set("trail",trail);set("reaction",play);set("yarn",yarn);set("windowed",windowed);
    for(int k=0;k<4;k++) {
        save_pick(file,keys[k],slots[k]);
        g_key_file_set_integer(file,keys[k],"volume",gain[k]);
    }
    if(has_previous)save_pick(file,"previous",previous);
    gsize len=0;
    char* text=g_key_file_to_data(file,&len,nullptr);
    bool ok=g_file_set_contents_full((dir+"/settings.ini").c_str(),text,len,
        G_FILE_SET_CONTENTS_CONSISTENT,0600,nullptr);
    g_free(text);
    g_key_file_unref(file);
    return ok;
}
bool Resources::custom(const string& path,const string& save_to) {
    GStatBuf info{};
    int w=0,h=0;
    if(g_stat(path.c_str(),&info) || info.st_size>8*1024*1024 || info.st_size<8)return false;
    auto f=gdk_pixbuf_get_file_info(path.c_str(),&w,&h);
    if(!f || take(gdk_pixbuf_format_get_name(f))!="png" || w<1 || h<1 || w>4096 || h>4096)return false;
    GdkPixbuf *b=png(path,128);
    if(!b)return false;
    if(!save_to.empty()){
        gchar* data=nullptr;
        gsize len=0;
        bool ok=gdk_pixbuf_save_to_buffer(b,&data,&len,"png",nullptr,nullptr) &&
            g_file_set_contents_full(save_to.c_str(),data,len,G_FILE_SET_CONTENTS_CONSISTENT,0600,nullptr);
        g_free(data);
        if(!ok){g_object_unref(b);return false;}
    }
    g_clear_object(&toys[6]);
    toys[6]=b;
    return true;
}
bool Resources::init(string dir,Settings& s) {
    root=dir+"/";
    catalog=json_object_from_file((root+"Catalog.json").c_str());
    if (!catalog || !get(catalog,"locales") || json_object_array_length(get(catalog,"locales"))!=5)return false;
    icon=png(root+"AppIcon.png",128);
    if(!icon)return false;
    for (int k=0;k<3;k++)for(int i=0;i<count[k];i++){
        auto path=root+"partner-"+to_string(k)+"-"+to_string(Pick{k,i}.art())+".png";
        auto b=png(path,152);
        if(!b){g_warning("Missing preview: %s",path.c_str());return false;}
        thumbs[k].push_back(b);
    }
    for(int i=0;i<6;i++){
        toys[i]=png(root+"toy-"+to_string(i)+".png",128);
        if(!toys[i])return false;
    }
    if(!custom(s.dir+"/toy.png") && s.toy==6)s.toy=0;
    return true;
}
Resources::~Resources() {
    for(auto& row:thumbs)for(auto b:row)g_object_unref(b);
    for(auto b:toys)if(b)g_object_unref(b);
    g_clear_object(&icon);
    if(catalog)json_object_put(catalog);
}
const char* App::word(const char* key,int index) const {
    auto obj=get(at(get(res.catalog,"locales"),prefs.lang),key);
    return str(index<0?obj:at(obj,index));
}
const char* App::name(Pick p) const {
    static const char* groups[]={"cat","bubu","balls","duo"};
    return word(groups[p.kind],p.index);
}
}
