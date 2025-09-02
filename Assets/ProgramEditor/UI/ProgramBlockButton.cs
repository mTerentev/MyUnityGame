using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class ProgramBlockButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public ProgramEditor editor;
    public GameObject programBlock;

    private GameObject newProgramBlock;

    public void OnBeginDrag(PointerEventData eventData)
    {
        newProgramBlock = Instantiate(programBlock);
        newProgramBlock.transform.SetParent(editor.gameObject.transform.GetChild(0).GetChild(1).transform, false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        newProgramBlock.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
