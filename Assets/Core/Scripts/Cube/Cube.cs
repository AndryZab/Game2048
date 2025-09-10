using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Cube : FigureBase
{
    protected override void MergeSound()
    {
        AudioManager.Instance.PlayOneShot(SoundType.MergeCube);
    }
   
}
