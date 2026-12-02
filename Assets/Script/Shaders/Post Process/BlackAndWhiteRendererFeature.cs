using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;


public class BlackAndWhiteRendererFeature : ScriptableRendererFeature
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

    private class BwPassData
    {
        public TextureHandle source;
        public Material material;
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
            var bw = VolumeManager.instance.stack.GetComponent<BlackAndWhiteVolume>();
            if (bw == null || !bw.IsActive())
                return;

            float intensity = bw.intensity.value;
            var resources = frameData.Get<UniversalResourceData>();

            if (resources.isActiveTargetBackBuffer)
                return;

            TextureHandle target = resources.activeColorTexture;

            if (!target.IsValid())
                return; 

            var desc =  renderGraph.GetTextureDesc(target);
            desc.clearBuffer = false;
            desc.name = "BW_TempCopy";
            TextureHandle tempCopy = renderGraph.CreateTexture(desc);

            //Pass 1 copy target temp copy 
            using (var b = renderGraph.AddRasterRenderPass<CopyPassData>("BW Copy", out var pd))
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
            using (var b = renderGraph.AddRasterRenderPass<BwPassData>("BW Apply", out var pd))
            {
                b.UseTexture(tempCopy, AccessFlags.Read);
                b.SetRenderAttachment(target, 0);

                pd.source = tempCopy;
                pd.material = _mat;
                pd.intensity = intensity; 

                b.SetRenderFunc((BwPassData data, RasterGraphContext ctx) =>
                {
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
            settings.shader = Shader.Find("Custom/BlackAndWhite");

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
