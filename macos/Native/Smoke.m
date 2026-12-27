#import "App.h"
#import "Controls.h"

static void check(BOOL valid, NSString *message) {
    if (!valid) [NSException raise:@"PawSmokeCheck" format:@"%@",message];
}

// Render only our own view hierarchy, without screen recording or generating
// global input. No access to other windows or the user's desktop is needed.
BOOL PCSnapshot(NSView *view, NSString *filename) {
    NSString *out=NSProcessInfo.processInfo.environment[@"PAW_QA_DIR"];
    if (!out.length) return YES;
    [view layoutSubtreeIfNeeded];
    [view displayIfNeeded];
    NSBitmapImageRep *bitmap=[view bitmapImageRepForCachingDisplayInRect:view.bounds];
    if (!bitmap) return NO;
    [view cacheDisplayInRect:view.bounds toBitmapImageRep:bitmap];
    // An unrelated right-hand pane once cleared the live preview when
    // AppKit handed it a dirty rect larger than its bounds. Check the actual
    // composited pixels, not just whether a stage image was supplied.
    if (NSWidth(view.bounds)==936 && NSHeight(view.bounds)==578) {
        CGFloat ratio=bitmap.pixelsWide/NSWidth(view.bounds);
        NSColor *(^sample)(int,int)=^NSColor *(int x,int y) {
            return [[bitmap colorAtX:round(x*ratio) y:round(y*ratio)]
                colorUsingColorSpace:NSColorSpace.sRGBColorSpace];
        };
        BOOL colored=NO;
        for (int y=50;y<520;y+=50) {
            NSColor *p=sample(81,y);
            if (fmax(p.redComponent,p.blueComponent)-fmin(p.redComponent,p.blueComponent)>.055) colored=YES;
        }
        check(colored,@"studio preview is hidden");
        check(sample(21,21).alphaComponent>.99 && sample(21,556).alphaComponent>.99 &&
              sample(374,21).alphaComponent>.99 && sample(374,556).alphaComponent>.99,
              @"missing background behind the rounded preview");
    }
    NSData *data=[bitmap representationUsingType:NSBitmapImageFileTypePNG properties:@{}];
    return data.length>1000 && [data writeToFile:[out stringByAppendingPathComponent:filename] atomically:YES];
}

static PCChoice *button(NSView *root, SEL sel, NSInteger tag) {
    for (NSView *child in root.subviews) {
        if ([child isKindOfClass:PCChoice.class]) {
            PCChoice *choice=(PCChoice *)child;
            if (choice.action==sel && choice.tag==tag) return choice;
        }
        PCChoice *nested=button(child,sel,tag);
        if (nested) return nested;
    }
    return nil;
}

// Exercise bitmap conversion with a synthetic picture, without TCC access.
static void testSpace(void) {
    uint32_t *pixels=calloc(320*224,sizeof(*pixels));
    CGColorSpaceRef colors=CGColorSpaceCreateDeviceRGB();
    CGContextRef ctx=CGBitmapContextCreate(NULL,640,448,8,640*4,colors,
        kCGBitmapByteOrder32Little | (CGBitmapInfo)kCGImageAlphaPremultipliedFirst);
    CGColorSpaceRelease(colors);
    check(ctx && pixels,@"sample test allocation");
    CGContextSetRGBFillColor(ctx,1,1,1,1);
    CGContextFillRect(ctx,CGRectMake(0,0,640,448));
    CGContextSetRGBFillColor(ctx,0,0,0,1);
    CGContextFillRect(ctx,CGRectMake(0,224,320,224));
    CGImageRef sample=CGBitmapContextCreateImage(ctx);
    check(!PCPaintSpace(NULL,320,224,pixels) && !PCPaintSpace(sample,640,448,pixels),
          @"reject invalid sample buffers");
    check(PCPaintSpace(sample,320,224,pixels) && !(pixels[11*320+21]&0xffffff) &&
          (pixels[11*320+280]&0xffffff)==0xffffff && (pixels[180*320+21]&0xffffff)==0xffffff,
          @"sample orientation and scale");
    CGImageRelease(sample);
    CGContextRelease(ctx);
    free(pixels);
}

@implementation PCApp (Smoke)
- (void)smoke {
    PCStudio *ui=self.studio;
    NSWindow *window=ui.window;
    PCModel *model=self.model;
    NSView *root=window.contentView;
    check(window.visible && !self.pet.visible,@"studio launch");
    check(self.frames>=6 && ui.stage.picture.valid,@"main run-loop animation timer");
    NSPoint target=[ui.stage convertPoint:NSMakePoint(144,166) toView:root.superview];
    check([root hitTest:target]==ui.stage,@"live preview mouse target");
    check(!ui.stage.mouseDownCanMoveWindow,@"dragging the kitten must not drag Studio");
    check(self.sound.loaded==16,@"decode 16 offline audio clips");
    check(self.item.menu!=nil && self.item.button!=nil,@"status bar");
    [self menuNeedsUpdate:self.item.menu];
    check(self.item.menu.numberOfItems>=11,@"status menu items");
    check(PCButtons(1,NSEventModifierFlagOption)==4 &&
        PCButtons(1,NSEventModifierFlagControl)==2 && PCButtons(2,0)==2,@"trackpad mapping");
    NSPoint local=PCLocal(NSMakePoint(-750,1040),NSMakeRect(-1280,80,1280,1000));
    check(local.x==530 && local.y==40,@"screen origins");
    check([[PCPick load:@{@"index":@88,@"size":@4,@"place":@7} kind:PCCat].values[@"place"] intValue]==0,
        @"invalid settings");
    check([PCPick load:@{@"index":@2} kind:PCBubu].model==4,@"reserved expression slots");
    testSpace();
    check(!model.findSpace && !model.reduced && model.distance==0,@"private by default");
    for (int kind=0;kind<4;kind++) for(int i=0;i<7;i++) {
        PCPick *p=[PCPick load:@{@"place":@(i)} kind:kind];
        check(p.place==i && p.spot==(i==PCPlayful ? -2 : i-1) && p.fixed==(p.spot>=0),
              @"all seven modes for all four partner groups");
    }
    for (int i=0;i<7;i++) check([model toyImage:i].valid,@"toy assets");
    for (int k=0;k<4;k++) {
        PCPick *p=[model.slots[k] copy];
        NSArray *names=[model names:k];
        for (NSInteger i=0;i<(NSInteger)names.count;i++) {
            p.index=i;
            check([model thumb:p].valid,@"gallery art");
        }
    }
    __block double time=CACurrentMediaTime();
    void (^step)(int)=^(int frames){
        for (int i=0;i<frames;i++) {
            @autoreleasepool { time+=1./60; [self drawAt:time]; }
        }
    };
    void (^snap)(NSString *)=^(NSString *name){
        step(2);
        check(ui.stage.picture.valid,@"stage image");
        check(PCSnapshot(root,[name stringByAppendingString:@".png"]),name);
    };
    window.appearance=[NSAppearance appearanceNamed:NSAppearanceNameAqua];
    step(15);
    check(PCSnapshot(ui.stage,@"00-stage.png"),@"standalone live stage");
    snap(@"01-cats");
    check([model names:PCCat].count==15,@"pets gallery count");
    check(model.live.index==14 && model.live.size==0,@"first launch starts on Huang Wuyi small");
    for (NSInteger idx=12;idx<=14;idx++) {
        PCChoice *pet=button(root,NSSelectorFromString(@"pick:"),idx);
        check(pet!=nil && pet.art.valid,@"new pet thumbnail");
        [pet performClick:nil]; step(30);
        check(ui.draft.index==idx && model.live.index==14,@"new pet preview");
        check([PCPick load:ui.draft.values kind:PCCat].index==idx,@"new pet settings");
        snap(idx==12 ? @"01-red-panda" : idx==13 ? @"01-cameo" : @"01-huang-wuyi");
    }
    [ui look:0]; step(2);
    NSEvent *optionClick=[NSEvent mouseEventWithType:NSEventTypeLeftMouseDown
        location:[ui.stage convertPoint:NSMakePoint(171,195) toView:nil]
        modifierFlags:NSEventModifierFlagOption timestamp:time windowNumber:window.windowNumber
        context:nil eventNumber:1 clickCount:1 pressure:1];
    [ui.stage mouseDown:optionClick]; step(15);
    PCChoice *coat=button(root,NSSelectorFromString(@"pick:"),3);
    check(coat!=nil,@"cat click target");
    [coat performClick:nil];
    check(ui.draft.index==3 && model.live.index==14,@"preview is not live");
    [ui page:1];
    PCChoice *meow=button(root,NSSelectorFromString(@"play:"),4);
    check(meow!=nil,@"action click target");
    [meow performClick:nil]; step(17);
    snap(@"02-actions");
    [ui page:0]; [ui family:PCBubu]; step(12);
    snap(@"03-bubu");
    [ui pin];
    check(ui.draft.place==5 && ui.draft.pinX>=0 && ui.draft.pinY<=1,@"free placement");
    [ui family:PCBalls]; [self playAction:5]; step(18);
    snap(@"04-balls");
    [ui family:PCDuo]; [self playAction:9]; step(22);
    check(PCSnapshot(ui.stage,@"00-duo.png"),@"standalone duo stage");
    snap(@"05-duo");
    [ui family:PCCat]; [ui page:2]; step(3);
    snap(@"06-toys");
    NSURL *user=[NSBundle.mainBundle URLForResource:@"toy-3" withExtension:@"png"];
    check([model importPNG:user] && model.custom.valid && model.toy==6,@"custom PNG");
    model.language=2; model.hotkeyAvailable=YES;
    window.appearance=[NSAppearance appearanceNamed:NSAppearanceNameDarkAqua];
    [ui page:3]; [ui refresh];
    snap(@"07-settings-en-dark");
    [ui page:0]; [ui family:PCBubu]; [ui look:14]; step(18);
    snap(@"07-bubu-en-dark");
    for (int lang=1;lang<5;lang++) {
        model.language=lang;
        [ui refresh];
        [ui family:lang%4];
        [ui page:0]; step(2);
        snap([NSString stringWithFormat:@"08-gallery-%d",lang]);
    }
    [self dismiss]; step(4);
    check(!window.visible && model.live.kind==0 && model.live.index==14,@"dismiss cancels draft");
    check(self.pet.visible && !self.pet.opaque && self.pet.ignoresMouseEvents &&
        !self.pet.canBecomeKeyWindow && !self.pet.hasShadow,@"transparent desktop panel");
    check(self.pet.canvas.picture.valid && self.accessory.visible && self.accessory.ignoresMouseEvents,
        @"click-through toy and pet");
    check(PCSnapshot(self.pet.canvas,@"09-transparent.png"),@"transparent picture");
    [self togglePause]; step(1);
    check(model.paused && !self.pet.visible && !self.accessory.visible,@"pause");
    [self togglePause]; step(2);
    check(!model.paused && self.pet.visible,@"resume");
    [self open]; [ui family:PCBubu]; [ui look:2]; [ui pin];
    PCChoice *apply=button(root,NSSelectorFromString(@"apply:"),0);
    check(apply!=nil,@"apply click target");
    [apply performClick:nil]; step(3);
    check(model.live.kind==PCBubu && model.live.model==4 && model.live.place==5 &&
        model.previous.kind==PCCat && !window.visible && !self.accessory.visible,@"apply, pin and history");
    for (NSInteger k=2;k<=3;k++) {
        [self apply:model.slots[k]]; step(2);
        [self react:4 scroll:0]; step(6);
        check(self.pet.visible && self.pet.canvas.picture.valid,@"desktop gallery");
        check(self.rear.visible==(k==PCDuo) && self.rear.ignoresMouseEvents,@"duo layering");
        if (k==PCDuo) check(self.rear.canvas.picture.valid && self.rear.level<self.pet.level,@"cat behind Bubu");
    }
    [self apply:model.previous]; step(1);
    check(model.live.kind==PCBalls && model.previous.kind==PCDuo && !self.rear.visible,@"restore previous");
    model.levels[PCBalls]=@61;
    model.muted=YES; step(1);
    check([model gain:PCBalls]==0,@"mute");
    model.muted=NO;
    check([model gain:PCBalls]==61 && [model gain:PCCat]==35,@"independent gain");
    model.distance=2;model.findSpace=YES;model.reduced=YES;
    model.slots[PCCat].place=PCPlayful;model.slots[PCDuo].place=PCCustom;
    PCModel *restored=[[PCModel alloc] initForTest:YES values:model.values];
    check(restored.findSpace && restored.reduced && restored.distance==2 &&
          restored.slots[PCCat].spot==-2 && restored.slots[PCDuo].spot==4,@"companion preferences");
    check([restored.values isEqual:model.values] && restored.custom.valid &&
        restored.slots[PCBubu].place==5 && restored.previous.kind==PCDuo,@"preference round trip");
    fprintf(stdout,"AppKit OK: %ld frames, %lu WAVs decoded, %lu play calls accepted, 5 languages, 4 roles, apply/back, pause and mouse passthrough.\n",
        (long)self.frames,(unsigned long)self.sound.loaded,(unsigned long)self.sound.triggered);
    fflush(stdout);
    [self finishTest:0];
}
@end
