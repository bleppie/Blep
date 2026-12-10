/*

  Allows you to use a 3d object on a canvas as a widget. Basically handles
  fading in and out.

*/

using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Blep;

public class RenderWidget : Widget {

    // Cache of material color propreties for each Renderer in the hierarchy
    private List<MaterialColorProperty> _cache;

    private static IEnumerable<MaterialColorProperty> _BuildCache(Material material) =>
        material
        .GetPropertyNames(MaterialPropertyType.Vector)
        .Where(propertyName => propertyName.Contains("Color")) // Material.HasColor returns all Vectors
        .Select(propertyName => new MaterialColorProperty(material, propertyName))
        ;

    private static IEnumerable<MaterialColorProperty> _BuildCache(Renderer renderer) =>
        renderer
        .materials.Select(material => _BuildCache(material))
        .SelectMany(s => s)
        ;

    private static IEnumerable<MaterialColorProperty> _BuildCache(Transform root) =>
        root
        .GetComponentsInChildren<Renderer>(true)
        .Select(renderer => _BuildCache(renderer))
        .SelectMany(s => s)
        ;


    public void Awake() {
        _cache = _BuildCache(transform).ToList();
    }

    protected override Tween DOShowSub(bool showOrHide) {
        var settings = showOrHide ? showSettings : hideSettings;
        var duration = settings.duration;
        var alpha = showOrHide ? 1.0f : 0.0f;

        var seq = DOTween.Sequence();
        foreach (var item in _cache) {
            seq.Join(showOrHide ? item.DORestore(duration) : item.DOFade(0, duration));
        }
        seq.SetEase(settings);
        return seq;
    }
}
