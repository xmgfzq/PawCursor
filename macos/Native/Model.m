#import "Paw.h"
#import <AVFoundation/AVFoundation.h>
#import <ImageIO/ImageIO.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

static const NSInteger counts[] = {15,23,16,1};
static NSInteger integer(id value, NSInteger low, NSInteger high, NSInteger fallback) {
    if (![value isKindOfClass:NSNumber.class]) return fallback;
    NSInteger v = [value integerValue];
    return v < low || v > high ? fallback : v;
}
static double pinFraction(id value) {
    if (![value isKindOfClass:NSNumber.class]) return .5;
    double x=[value doubleValue];
    return isfinite(x) ? fmin(1,fmax(0,x)) : .5;
}

@implementation PCPick
+ (instancetype)load:(NSDictionary *)v kind:(NSInteger)kind {
    if (![v isKindOfClass:NSDictionary.class]) v=nil;
    PCPick *p=[PCPick new];
    p.kind=kind;
    // First launch starts on Huang Wuyi (coat 14), small size.
    p.index=integer(v[@"index"],0,counts[kind]-1,kind==PCBalls ? 15 : kind==PCCat ? 14 : 0);
    p.size=integer(v[@"size"],0,2,kind==PCCat ? 0 : 1);
    p.place=integer(v[@"place"],PCSmart,PCPlayful,PCSmart);
    p.pinX=pinFraction(v[@"x"]);
    p.pinY=pinFraction(v[@"y"]);
    p.display=(uint32_t)integer(v[@"screen"],0,UINT32_MAX,0);
    return p;
}
- (NSInteger)model {
    if (_kind==PCBubu) return _index<2 ? _index : _index+2;
    if (_kind==PCBalls) return _index+25;
    return _index;
}
- (BOOL)figure { return _kind==PCBubu || _kind==PCBalls; }
- (BOOL)fixed { return _place>PCSmart && _place<=PCCustom; }
- (int)spot { return _place==PCPlayful ? -2 : (int)_place-1; }
- (BOOL)group { return _kind==PCBalls && self.model==40; }
- (NSDictionary *)values {
    return @{@"kind":@(_kind),@"index":@(_index),@"size":@(_size),@"place":@(_place),
             @"screen":@(_display),@"x":@(_pinX),@"y":@(_pinY)};
}
- (id)copyWithZone:(NSZone *)zone { return [PCPick load:self.values kind:_kind]; }
@end

static NSInteger defaultLanguage(void) {
    for (NSString *tag in NSLocale.preferredLanguages) {
        if ([tag hasPrefix:@"zh"]) return [tag containsString:@"Hant"] || [tag containsString:@"HK"] ||
            [tag containsString:@"TW"] || [tag containsString:@"MO"] ? 1 : 0;
        if ([tag hasPrefix:@"ja"]) return 3;
        if ([tag hasPrefix:@"ko"]) return 4;
        if ([tag hasPrefix:@"en"]) return 2;
    }
    return 2;
}

@implementation PCModel {
    NSInteger _active;
    NSMutableDictionary<NSString *,NSImage *> *_images;
    NSData *_userPNG;
}
- (instancetype)initForTest:(BOOL)testing {
    NSDictionary *v=testing ? nil : [NSUserDefaults.standardUserDefaults dictionaryForKey:@"Studio1"];
    return [self initForTest:testing values:v];
}
- (instancetype)initForTest:(BOOL)testing values:(NSDictionary *)v {
    if ((self=[super init])) {
        _testing=testing;
        NSURL *file=[NSBundle.mainBundle URLForResource:@"Catalog" withExtension:@"json"];
        NSData *raw=file ? [NSData dataWithContentsOfURL:file] : nil;
        _data=raw ? [NSJSONSerialization JSONObjectWithData:raw options:0 error:nil] : nil;
        if ([_data[@"locales"] count]!=5 || [_data[@"sounds"] count]!=16) return nil;
        _images=[NSMutableDictionary dictionary];
        _firstLaunch=!v;
        _language=integer(v[@"language"],0,4,testing ? 0 : defaultLanguage());
        _active=integer(v[@"active"],0,3,0);
        NSMutableArray *picks=[NSMutableArray array];
        _levels=[NSMutableArray array];
        for (NSInteger k=0;k<4;k++) {
            NSString *key=[NSString stringWithFormat:@"slot%ld",(long)k];
            [picks addObject:[PCPick load:v[key] kind:k]];
            NSString *level=[NSString stringWithFormat:@"gain%ld",(long)k];
            [_levels addObject:@(integer(v[level],0,100,35))];
        }
        _slots=picks;
        NSDictionary *last=v[@"last"];
        if ([last isKindOfClass:NSDictionary.class]) {
            NSInteger k=integer(last[@"kind"],0,3,-1);
            if (k>=0) _previous=[PCPick load:last kind:k];
        }
        _muted=integer(v[@"mute"],0,1,0);
        _paused=integer(v[@"pause"],0,1,0);
        _play=integer(v[@"play"],0,1,1);
        _yarn=integer(v[@"yarn"],0,1,1);
        _trail=integer(v[@"trail"],0,1,1);
        _shortcut=integer(v[@"shortcut"],0,1,1);
        _reduced=integer(v[@"reduced"],0,1,0);
        _findSpace=integer(v[@"findSpace"],0,1,0);
        _distance=integer(v[@"distance"],0,2,0);
        _toy=integer(v[@"toy"],0,6,0);
        if ([v[@"png"] isKindOfClass:NSData.class]) {
            _userPNG=v[@"png"];
            _custom=[[NSImage alloc] initWithData:_userPNG];
        }
        if (_toy==6 && !_custom) _toy=0;
    }
    return self;
}
- (NSDictionary *)values {
    NSMutableDictionary *v=[@{@"language":@(_language),@"active":@(_active),@"mute":@(_muted),
        @"pause":@(_paused),@"yarn":@(_yarn),@"trail":@(_trail),@"toy":@(_toy),@"play":@(_play),
        @"shortcut":@(_shortcut),@"reduced":@(_reduced),@"findSpace":@(_findSpace),
        @"distance":@(_distance)} mutableCopy];
    for (NSUInteger k=0;k<4;k++) {
        v[[NSString stringWithFormat:@"slot%lu",(unsigned long)k]]=_slots[k].values;
        v[[NSString stringWithFormat:@"gain%lu",(unsigned long)k]]=_levels[k];
    }
    if (_previous) v[@"last"]=_previous.values;
    if (_userPNG) v[@"png"]=_userPNG;
    return v;
}
- (void)save {
    if (!_testing) [NSUserDefaults.standardUserDefaults setObject:self.values forKey:@"Studio1"];
}
- (PCPick *)live { return _slots[_active]; }
- (void)select:(PCPick *)pick {
    if (![pick.values isEqual:self.live.values]) {
        _previous=[self.live copy];
        _active=pick.kind;
        NSMutableArray *a=[_slots mutableCopy];
        a[_active]=[pick copy];
        _slots=a;
    }
    _paused=NO;
    [self save];
}
- (NSDictionary *)words { return _data[@"locales"][_language]; }
- (NSString *)local:(NSString *)pipe {
    NSArray *strings=[pipe componentsSeparatedByString:@"|"];
    return strings.count==5 ? strings[_language] : strings.firstObject;
}
- (NSArray<NSString *> *)names:(NSInteger)kind {
    return self.words[@[@"cat",@"bubu",@"balls",@"duo"][kind]];
}
- (NSString *)name:(PCPick *)pick { return [self names:pick.kind][pick.index]; }
- (NSImage *)image:(NSString *)name {
    NSImage *img=_images[name];
    if (!img) {
        NSURL *url=[NSBundle.mainBundle URLForResource:name withExtension:@"png"];
        if (url) img=[[NSImage alloc] initWithContentsOfURL:url];
        if (img) _images[name]=img;
    }
    return img;
}
- (NSImage *)thumb:(PCPick *)pick {
    NSString *key=[NSString stringWithFormat:@"partner-%ld-%ld",(long)pick.kind,(long)pick.model];
    if (pick.kind!=PCDuo) return [self image:key];
    if (!_images[key]) {
        NSImage *cat=[self image:@"partner-0-6"], *bubu=[self image:@"partner-1-0"];
        _images[key]=[NSImage imageWithSize:NSMakeSize(192,128) flipped:NO drawingHandler:^BOOL(NSRect r){
            [cat drawInRect:NSMakeRect(0,0,128,128)];
            [bubu drawInRect:NSMakeRect(93,0,99,99)];
            return YES;
        }];
    }
    return _images[key];
}
- (NSImage *)toyImage:(NSInteger)index {
    if (index==6 && _custom) return _custom;
    return [self image:[NSString stringWithFormat:@"toy-%ld",(long)index]];
}
- (BOOL)importPNG:(NSURL *)url {
    // Store a small local copy, never an alias to an external image.
    CGImageSourceRef src=CGImageSourceCreateWithURL((__bridge CFURLRef)url,NULL);
    if (!src) return NO;
    CGImageRef img=NULL;
    CFStringRef type=CGImageSourceGetType(src);
    if (type && CFEqual(type,(__bridge CFStringRef)UTTypePNG.identifier)) {
        NSDictionary *options=@{(__bridge NSString *)kCGImageSourceCreateThumbnailFromImageAlways:@YES,
            (__bridge NSString *)kCGImageSourceCreateThumbnailWithTransform:@YES,
            (__bridge NSString *)kCGImageSourceThumbnailMaxPixelSize:@128};
        img=CGImageSourceCreateThumbnailAtIndex(src,0,(__bridge CFDictionaryRef)options);
    }
    CFRelease(src);
    if (!img) return NO;
    NSBitmapImageRep *rep=[[NSBitmapImageRep alloc] initWithCGImage:img];
    CGImageRelease(img);
    NSData *png=[rep representationUsingType:NSBitmapImageFileTypePNG properties:@{}];
    NSImage *decoded=png ? [[NSImage alloc] initWithData:png] : nil;
    if (!decoded) return NO;
    _userPNG=png;
    _custom=decoded;
    _toy=6;
    [self save];
    return YES;
}
- (NSInteger)gain:(NSInteger)kind { return _muted ? 0 : _levels[kind].integerValue; }
@end

@implementation PCSound {
    NSMutableDictionary<NSNumber *,AVAudioPlayer *> *_bank;
    NSInteger _gain;
}
- (instancetype)initWithNames:(NSArray *)names {
    if ((self=[super init])) {
        _bank=[NSMutableDictionary dictionary];
        _gain=-1;
        for (NSUInteger i=0;i<names.count;i++) {
            NSURL *url=[NSBundle.mainBundle URLForResource:names[i] withExtension:@"wav"];
            NSError *err=nil;
            AVAudioPlayer *player=url ? [[AVAudioPlayer alloc] initWithContentsOfURL:url error:&err] : nil;
            if (!player || player.duration<=0) {
                NSLog(@"Cannot load sound %@ (%@)",names[i],err);
                continue;
            }
            _bank[@(i)]=player;
            _loaded++;
        }
    }
    return self;
}
- (void)stop { for (AVAudioPlayer *p in _bank.allValues) if (p.playing) [p stop]; }
- (void)play:(uint32_t)bits gain:(NSInteger)gain {
    if (gain!=_gain) {
        _gain=gain;
        for (AVAudioPlayer *p in _bank.allValues) p.volume=gain/100.f;
        if (gain==0) [self stop];
    }
    if (!bits || gain==0) return;
    if (bits & (1u<<16)) {
        for (NSNumber *k in @[@7,@9,@10]) [_bank[k] stop];
    }
    for (NSUInteger i=0;i<16;i++) if (bits & (1u<<i)) {
        AVAudioPlayer *p=_bank[@(i)];
        p.currentTime=0;
        if ([p play]) _triggered++;
    }
}
@end
