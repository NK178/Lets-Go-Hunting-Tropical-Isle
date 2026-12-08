using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;


public class GlassShatterRendererFeature : ScriptableRendererFeature
{

    [System.Serializable]
    public class Settings
    {
        public RenderPassEvent passEvent = RenderPassEvent.BeforeRenderingPostProcessing;
        public Shader shader;
    }

    private class CopyPassData
    {
        public TextureHandle source; 
    }

    private class GlassShatterPassData
    {
        public TextureHandle source;
        public Material material;

        public Texture crackNormal;
        public Texture crackMask;

        public Color crackTint;
        public Vector2 impactPoint;

        public float strength;     
        public float tiling; 
        public float softness; 
        public float progress; 
        public float intensity; 
    }
        
    private sealed class Pass : ScriptableRenderPass {
        private readonly Material _mat; 
        public Pass(Material mat)
        {
            _mat = mat;
        }
        public void Dispose() { }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            if (_mat == null)
                return;

            var cameraData = frameData.Get<UniversalCameraData>();
            if (cameraData.isPreviewCamera)
                return;

            //Volume look up 
            var gh = VolumeManager.instance.stack.GetComponent<GlassShatterVolume>();
            if (gh == null || !gh.IsActive())
                return;

            //Damn tryna remember how everything goes , gotta set up all the values here 
            Texture crackNormal = gh.crackNormal.value;
            Texture crackMask = gh.crackMask.value;

            Color crackTint = gh.crackTint.value;
            Vector2 impactPoint = gh.impactPoint.value;

            float strength = gh.strength.value;
            float tiling = gh.tiling.value;
            float progress = gh.progress.value; 
            float softness = gh.softness.value; 
            float intensity = gh.intensity.value;

            //pd.crackNormal = crackNormal;
            //pd.crackMask = crackMask;

            //pd.crackTint = crackTint;
            //pd.impactPoint = impactPoint;

            //pd.strength = strength;
            //pd.tiling = tiling;
            //pd.progress = progress;
            //pd.softness = softness;
            //pd.intensity = intensity;

            var resources = frameData.Get<UniversalResourceData>();

            if (resources.isActiveTargetBackBuffer)
                return;

            TextureHandle target = resources.activeColorTexture;

            if (!target.IsValid())
                return; 

            var desc =  renderGraph.GetTextureDesc(target);
            desc.clearBuffer = false;
            desc.name = "GH_TempCopy";
            TextureHandle tempCopy = renderGraph.CreateTexture(desc);

            //Pass 1 copy target temp copy 
            using (var b = renderGraph.AddRasterRenderPass<CopyPassData>("GH TempCopy", out var pd))
            {
                b.UseTexture(target, AccessFlags.Read);
                b.SetRenderAttachment(tempCopy, 0);

                pd.source = target;
                b.SetRenderFunc((CopyPassData data, RasterGraphContext ctx) =>
                {
                    Blitter.BlitTexture(
                        ctx.cmd,
                        data.source,
                        new Vector4(1f, 1f, 0f, 0f),
                        0,
                        false
                     );
                });
            }

            //Pass 2 apply BW tempcopy -> target
            using (var b = renderGraph.AddRasterRenderPass<GlassShatterPassData>("GH Apply", out var pd))
            {
                b.UseTexture(tempCopy, AccessFlags.Read);
                b.SetRenderAttachment(target, 0);

                pd.source = tempCopy;
                pd.material = _mat;

                pd.crackNormal = crackNormal; 
                pd.crackMask = crackMask; 

                pd.crackTint = crackTint;
                pd.impactPoint = impactPoint;

                pd.strength = strength; 
                pd.tiling = tiling; 
                pd.progress = progress; 
                pd.softness = softness; 
                pd.intensity = intensity; 

                pd.intensity = intensity; 

                b.SetRenderFunc((GlassShatterPassData data, RasterGraphContext ctx) =>
                {
                    data.material.SetTexture("_CrackNormal", data.crackNormal);
                    data.material.SetTexture("_CrackMask", data.crackMask);

                    data.material.SetColor("_CrackTint", data.crackTint);
                    data.material.SetVector("_ImpactPoint", data.impactPoint);

                    data.material.SetFloat("_Strength", data.strength);
                    data.material.SetFloat("_Tiling", data.tiling);
                    data.material.SetFloat("_Progress", data.progress);
                    data.material.SetFloat("_Softness", data.softness);
                    data.material.SetFloat("_Intensity", data.intensity);
                        
                    Blitter.BlitTexture(
                        ctx.cmd,
                        data.source,
                        new Vector4(1f, 1f, 0f, 0f),
                        data.material,
                        0
                     );
                });
            }
        }
    }

    [SerializeField] private Settings settings = new Settings();

    private Material _material;
    private Pass _pass;


    public override void Create()
    {
        if (settings.shader == null)
            settings.shader = Shader.Find("Custom/GlassShatterShader");

        if (settings.shader != null)
        {
            _material = CoreUtils.CreateEngineMaterial(settings.shader);
        }

        _pass = new Pass(_material)
        {
            renderPassEvent = settings.passEvent
        };
    }


    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (_material == null)
            return;
        renderer.EnqueuePass(_pass);
    }

    protected override void Dispose(bool disposing)
    {
        _pass?.Dispose();
        CoreUtils.Destroy(_material); 
    }


}
