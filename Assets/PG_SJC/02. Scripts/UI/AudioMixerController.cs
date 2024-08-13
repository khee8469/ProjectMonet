using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

namespace Jc
{
    public enum SliderType { Master = 0, BGM, SFX}
    public class AudioMixerController : MonoBehaviour
    {
        [Header("에디터 세팅")]
        [SerializeField]
        private Slider slider;

        [SerializeField]
        private TextMeshProUGUI typeText;

        [SerializeField]
        private AudioMixer mixer;

        [Header("밸런싱")]
        [SerializeField]
        private int sliderIndex = 0;
        [SerializeField]
        private float[] sliderValues;

        private void Awake()
        {
            sliderValues = new float[3];
        }

        private void OnEnable()
        {
            slider.value = sliderValues[sliderIndex];
            typeText.text = ((SliderType)sliderIndex).ToString();
        }

        public void UpdateSliderValue()
        {
            sliderValues[sliderIndex] = slider.value;
            mixer.SetFloat(((SliderType)sliderIndex).ToString(), slider.value);

            if(slider.value <= -19f)
            {
                mixer.SetFloat(((SliderType)sliderIndex).ToString(), -80f);
            }
        }

        public void LeftArrowButton()
        {
            sliderIndex--;
            if (sliderIndex < 0) sliderIndex = 2;

            slider.value = sliderValues[sliderIndex];
            typeText.text = ((SliderType)sliderIndex).ToString();
        }
        public void RightArrowButton()
        {
            sliderIndex++;
            if (sliderIndex > 2) sliderIndex = 0;

            slider.value = sliderValues[sliderIndex];
            typeText.text = ((SliderType)sliderIndex).ToString();
        }
    }
}