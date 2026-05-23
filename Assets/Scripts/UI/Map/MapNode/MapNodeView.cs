using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class MapNodeView : MonoBehaviour
{
    private Transform Bg;
    private Transform UIButton;

    private Image bgImage;
    private Button nodeBtn;
    private Image nodeType;

    [SerializeField] private MapNodeData mapNodeData;

    public Color colorLocked = Color.gray;
    public Color colorAvailable = Color.clear;
    public Color colorCompleted = Color.green;

    private void Awake()
    {
        InitTransform();
    }

    private void Start()
    {
        InitComponent();
    }

    public async Task Setup(MapNodeData mapNodeData)
    {
        InitComponent();
        this.mapNodeData = mapNodeData;
        nodeBtn.onClick.AddListener(() => MapManager.Instance.OnNodeClicked(this.mapNodeData));
        UpdateVisuals(mapNodeData.currentState);
        await RefreshNodeType(mapNodeData.type);
        Debug.Log($"节点 {mapNodeData.id} 设置完成，类型: {mapNodeData.type}");
    }

    public void UpdateVisuals(NodeState state)
    {
        switch(state)
        {
            case NodeState.LOCKED:
                bgImage.color = colorLocked;
                nodeBtn.interactable = false;
                break;
            case NodeState.AVAILABLE:
                bgImage.color = colorAvailable;
                nodeBtn.interactable = true;
                break;
            case NodeState.COMPLETED:
                bgImage.color = colorCompleted;
                nodeBtn.interactable = false;
                break;
        }
    }

    private async Task RefreshNodeType(NodeType type)
    {
        AsyncOperationHandle<Sprite> handle;

        switch (type)
        {
            case NodeType.START:
                handle = Addressables.LoadAssetAsync<Sprite>("Battle");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            case NodeType.ELITE:
                handle = Addressables.LoadAssetAsync<Sprite>("Elite");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            case NodeType.BATTLE:
                handle = Addressables.LoadAssetAsync<Sprite>("Battle");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            case NodeType.BOSS:
                handle = Addressables.LoadAssetAsync<Sprite>("Boss");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            case NodeType.RESET:
                handle = Addressables.LoadAssetAsync<Sprite>("Reset");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            case NodeType.SHOP:
                handle = Addressables.LoadAssetAsync<Sprite>("Shop");
                await handle.Task;
                nodeType.sprite = handle.Result;
                break;
            default:
                break;
        }
    }

    private void InitTransform()
    {
        Bg = transform.Find("Bg");
        UIButton = transform.Find("UIButton");
    }

    private void InitComponent()
    {
        bgImage = Bg.GetComponent<Image>();
        nodeBtn = UIButton.GetComponent<Button>();
        nodeType = UIButton.GetComponent<Image>();
    }
}
