# Başsız Blender için Workbench render yardımcıları (düz gölgeleme önizleme).
import bpy, math, mathutils

def kur_sahne(w=900, h=700):
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_WORKBENCH'
    sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.image_settings.file_format = 'PNG'
    sh = sc.display.shading
    sh.light = 'STUDIO'
    sh.color_type = 'TEXTURE'
    sh.show_shadows = False
    sh.show_cavity = False
    sc.world = sc.world or bpy.data.worlds.new("W")
    sc.world.color = (0.85, 0.87, 0.9)
    sc.render.film_transparent = False
    return sc

def kamera(sc):
    cam = bpy.data.objects.get("RenderCam")
    if not cam:
        cd = bpy.data.cameras.new("RenderCam")
        cam = bpy.data.objects.new("RenderCam", cd)
        sc.collection.objects.link(cam)
    sc.camera = cam
    return cam

def bak(sc, cam, hedef, yon, mesafe, yol, ortho=None, lens=50):
    d = mathutils.Vector(yon).normalized()
    cam.location = mathutils.Vector(hedef) + d * mesafe
    dir_ = (mathutils.Vector(hedef) - cam.location).normalized()
    cam.rotation_euler = dir_.to_track_quat('-Z', 'Y').to_euler()
    if ortho:
        cam.data.type = 'ORTHO'; cam.data.ortho_scale = ortho
    else:
        cam.data.type = 'PERSP'; cam.data.lens = lens
    sc.render.filepath = yol
    bpy.ops.render.render(write_still=True)
