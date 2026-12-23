using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // Startup-only overlay; owns no save/settings state and reports stages, never invented percentages.
    public sealed class StartupLoadingView : MonoBehaviour
    {
        RawImage artwork;
        TextMeshProUGUI status;
        string stage="Preparing your journey";
        int dots=-1;
        public static StartupLoadingView Create(Transform owner,TMP_FontAsset font)
        {
            var root=new GameObject("Startup loading",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root.transform.SetParent(owner,false);
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1600,900);scaler.matchWidthOrHeight=.5f;
            var view=root.AddComponent<StartupLoadingView>();
            var plate=new GameObject("Loading background",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            plate.transform.SetParent(root.transform,false);Place(plate.rectTransform,0,0,1,1);plate.color=new Color(.045f,.065f,.07f,1);
            view.artwork=new GameObject("Title artwork",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter)).GetComponent<RawImage>();
            view.artwork.transform.SetParent(root.transform,false);Place(view.artwork.rectTransform,0,0,1,1);view.artwork.raycastTarget=false;view.artwork.enabled=false;
            var shade=new GameObject("Loading shade",typeof(RectTransform),typeof(Image)).GetComponent<Image>();shade.transform.SetParent(root.transform,false);Place(shade.rectTransform,0,0,1,1);shade.color=new Color(0,0,0,.55f);
            TextMeshProUGUI Label(string name,string text,float bottom,float top,float size)
            {
                var label=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
                label.transform.SetParent(root.transform,false);Place(label.rectTransform,.1f,bottom,.9f,top);label.font=font;label.fontSize=size;label.alignment=TextAlignmentOptions.Center;label.text=text;label.raycastTarget=false;return label;
            }
            var title=Label("Game title","INVISIBLE WARS",.53f,.72f,64);title.color=new Color32(245,215,150,255);title.fontStyle=FontStyles.Bold;
            view.status=Label("Loading status",view.stage,.31f,.42f,26);view.status.color=new Color32(240,231,210,255);
            return view;
        }
        public IEnumerator LoadArtwork()
        {
            var request=Resources.LoadAsync<Texture2D>("Story/Threshold");yield return request;
            if(request.asset is Texture2D texture)
            {
                artwork.texture=texture;var fitter=artwork.GetComponent<AspectRatioFitter>();fitter.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fitter.aspectRatio=texture.width/(float)texture.height;artwork.enabled=true;
            }
        }
        public void SetStatus(string text){stage=text;dots=-1;Update();}
        void Update()
        {
            int next=(int)(Time.unscaledTime*3)%4;if(next==dots||!status)return;
            dots=next;status.text=stage+new string('.',dots);
        }
        public void Dismiss(){gameObject.SetActive(false);Destroy(gameObject);}
        static void Place(RectTransform rect,float left,float bottom,float right,float top){rect.anchorMin=new Vector2(left,bottom);rect.anchorMax=new Vector2(right,top);rect.offsetMin=rect.offsetMax=Vector2.zero;}
    }
}
