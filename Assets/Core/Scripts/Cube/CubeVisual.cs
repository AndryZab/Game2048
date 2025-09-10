using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class CubeVisual : FigureVisualBase
{
    [SerializeField] private ParticleSystem visualEffect;
    public override void UpdateMergedVisual(int value)
    {
        base.UpdateMergedVisual(value);

        MergeEffect();
    }
    private void MergeEffect()
    {
        ParticleSystem effect = Instantiate(visualEffect, transform.position, Quaternion.identity);
        effect.transform.SetParent(transform, true);
        var main = effect.main;
        main.startColor = cubeRenderer.material.color;
        effect.gameObject.SetActive(true);
        effect.Play();

        StartCoroutine(DisableAfterEffect(effect));
    }

    private IEnumerator DisableAfterEffect(ParticleSystem ps)
    {
        while (ps.isPlaying)
            yield return null;

        ps.gameObject.SetActive(false);
    }

}
