
using UnityEngine;
using Oculus.Avatar2;
using static Oculus.Avatar2.CAPI;
using Unity.XR.CoreUtils;
using static SampleAvatarConfig;

public class ScaleInteractable : MonoBehaviour
{
    [Header("Avatar Object")]
    public GameObject remoteAvatarObject;
    public SampleAvatarEntity localAvatar;
    private SampleAvatarEntity remoteAvatar;
    [Header("Tooltip On Controller")]
    public TextMesh thumbstickTooltip;
    public TextMesh buttonATooltip;

    private float scaleSpeed = 0.1f;
    private float moveSpeed = 0.05f;
    private float rotateSpeed = 1f;
    public GameObject avatarPositionTracker;
    private GameObject lowerBodyHider;
    private GameObject iconObject;
    private GameObject rayGrabObject;
    private GameObject loadingObject;
    public GameObject cameraObject;
    private GameObject TooltipOnAvatar;
    private TextMesh tooltipOnAvatarText;
    private TextMesh tooltipTitle;
    public TextMesh lastActionText;
    public GameObject tooltipRemote;
    public GameObject recordTooltip;
    public gptTest gpt;
    public GameObject iconSpeakingRing;

    private Vector3 cylinderOffset = new Vector3(0,-0.1f,0);
    private Quaternion rotationOffset = Quaternion.Euler(0,0,270);
    private float toolTipScale = 0.01f;

    private int mode = 0;
    
    public Transform remoteRootJoint;
    private Transform localRootJoint;
    private bool aPressed = false;
    private bool cPressed = false;
    private float pressedTime;
    private Vector3 scale;
    private bool followMode = false;
    private int sizePresetMode = 0;
    private float[] sizePreset = { 1f, 0.5f, 0.1f };
    private Vector3 followOffset;
    private Quaternion followRotation;
    private Quaternion followRotationSaved = Quaternion.Euler(0,0,0);
    private bool grabbing = false;
    private int messangeTimeStamp = 0;
    private bool start = false;
    private int configureState = 0;
    const int totalConfigureState = 6;
    public networktest.appMode appMode;
    public networktest net;
    public TransformRecorder recordPlayer;
    string[] tooltips =
    {
        "Press X on left controller\nto enter configutarion mode.",
        "Press A to change between \nfullbody,half-body or icon.",
        "Press trigger on avatar to grab it,\nor use thumbstick change position of avatar.",
        "Press A to toggle follow mode",
        "Use right thumbstick to rotate avatar.",
        "Use right thumbstick to change scale of avatar,\nor press A to change between presets.",
    };

    //public bool legacyMode = false;
    private byte[] idleData = { 0x00, 0xB4, 0xB1, 0xB7, 0x00, 0x69, 0x03, 0x00, 0x09, 0x00, 0x60, 0x03, 0x17, 0x68, 0x8F, 0x3F, 0x31, 0x56, 0xA1, 0x00, 0x00, 0x90, 0x01, 0x00, 0x00, 0x40, 0x55, 0x4C, 0x00, 0x00, 0x08, 0x00, 0x80, 0xFF, 0xFF, 0x07, 0xC0, 0x03, 0xC0, 0x03, 0xC0, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x30, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x00, 0x02, 0xF0, 0x00, 0xF0, 0x00, 0xF0, 0x00, 0x00, 0xD8, 0xE0, 0x00, 0x00, 0xC0, 0xFE, 0xFF, 0x8D, 0xEE, 0xD7, 0xE8, 0x7E, 0x87, 0xA6, 0x1D, 0x2D, 0x93, 0x23, 0x01, 0x00, 0x20, 0x00, 0x00, 0x02, 0x00, 0xE0, 0xA1, 0x69, 0x47, 0xEB, 0xE4, 0x48, 0x00, 0x00, 0x08, 0x00, 0x80, 0x00, 0x00, 0xE8, 0xED, 0x01, 0x00, 0x00, 0x00, 0x30, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x00, 0xE6, 0xEA, 0x00, 0x00, 0x00, 0x00, 0x04, 0x00, 0x80, 0x00, 0x00, 0x08, 0x00, 0x00, 0xB9, 0x3A, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00, 0x20, 0x00, 0x00, 0x02, 0x00, 0x40, 0xCB, 0x8C, 0x00, 0x00, 0x00, 0xE0, 0x11, 0xFB, 0x07, 0x00, 0x80, 0x00, 0x00, 0x78, 0x09, 0x03, 0x00, 0x90, 0xC5, 0x3A, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x00, 0x5E, 0xC2, 0x00, 0x00, 0x64, 0xB1, 0x0E, 0x00, 0x80, 0x00, 0x00, 0x08, 0x00, 0x80, 0x04, 0x34, 0x39, 0x27, 0xC0, 0xA7, 0x26, 0xB0, 0xFA, 0xEB, 0x2D, 0x7B, 0x22, 0x6F, 0x32, 0x8D, 0x00, 0x00, 0x00, 0xE0, 0x0F, 0xFB, 0x07, 0x00, 0x80, 0xFF, 0xFF, 0x47, 0x40, 0x93, 0x73, 0x0A, 0x7C, 0x6A, 0x02, 0xAB, 0x43, 0x21, 0x4D, 0xD8, 0x0D, 0x19, 0xC5, 0x40, 0x22, 0x98, 0x01, 0xCE, 0x99, 0x38, 0x54, 0x0F, 0x1F, 0x8F, 0x9C, 0x98, 0x2E, 0x01, 0x00, 0x00, 0x80, 0xCB, 0xC4, 0x1F, 0x00, 0x00, 0x02, 0x00, 0xA0, 0x51, 0xCC, 0x21, 0xA2, 0x11, 0xE0, 0x76, 0x3E, 0xCC, 0x6C, 0xF2, 0xE5, 0x27, 0xF6, 0x82, 0xD3, 0xF1, 0xD1, 0x17, 0x88, 0x5E, 0x31, 0xEA, 0x78, 0xA2, 0xBD, 0xE2, 0xC3, 0xAA, 0xA4, 0xA1, 0xA4, 0xB1, 0x6E, 0x68, 0x81, 0x5D, 0xE1, 0x2F, 0x5C, 0x81, 0xB0, 0x2A, 0x69, 0xA8, 0x69, 0xAC, 0x9B, 0x81, 0x60, 0x4F, 0xF8, 0x8B, 0x7D, 0x60, 0x06, 0x0E, 0xBE, 0x67, 0x5C, 0x20, 0xF5, 0x41, 0x98, 0xEC, 0x80, 0x16, 0x1F, 0x30, 0xCE, 0xFF, 0x15, 0xCB, 0x1D, 0x46, 0xD4, 0xBD, 0x8E, 0x7F, 0x3A, 0x5A, 0x67, 0x93, 0x7D, 0x8F, 0xE3, 0x23, 0x64, 0x16, 0x0E, 0x4B, 0xE4, 0x85, 0xF6, 0x87, 0xB0, 0x7D, 0x08, 0x0A, 0x38, 0xA6, 0x0A, 0x97, 0x15, 0xDF, 0x7F, 0xC5, 0xBC, 0x88, 0x80, 0x3E, 0x73, 0x87, 0xF4, 0x8A, 0xD7, 0x08, 0xA0, 0x8A, 0xD6, 0x09, 0x9A, 0xE0, 0x1E, 0x07, 0x07, 0x9A, 0x85, 0x3A, 0xED, 0xB6, 0xF7, 0xFF, 0x41, 0x6C, 0xDF, 0x75, 0xFD, 0x5D, 0xD9, 0x3D, 0x37, 0xB5, 0xB7, 0xEE, 0xCE, 0x4B, 0x45, 0x60, 0x5D, 0x80, 0x3A, 0x12, 0xE7, 0x5B, 0x05, 0x78, 0x89, 0xB0, 0xD0, 0xAD, 0x78, 0xC9, 0x94, 0xD9, 0x2F, 0xA9, 0xDA, 0xC6, 0xFD, 0x1C, 0x81, 0x36, 0x66, 0x8A, 0x37, 0x7F, 0xBB, 0x16, 0xA2, 0x99, 0x90, 0xF2, 0x37, 0xE3, 0x35, 0xE7, 0x17, 0x03, 0xA0, 0x0F, 0x3A, 0x36, 0xCB, 0xFF, 0x95, 0x23, 0x6C, 0xE2, 0xD4, 0xDD, 0xC7, 0x9A, 0xFD, 0x4B, 0xCA, 0x4A, 0x8E, 0x63, 0xDE, 0x1F, 0x80, 0x99, 0x36, 0x3A, 0xE0, 0x87, 0x7C, 0x67, 0x73, 0xA7, 0x58, 0x3A, 0xC7, 0x5F, 0x68, 0x83, 0x58, 0x79, 0x08, 0x88, 0xF8, 0x2B, 0xD8, 0x5F, 0x68, 0x83, 0x58, 0x79, 0x18, 0x88, 0x28, 0x19, 0x88, 0x5C, 0x08, 0x84, 0x88, 0x78, 0xA8, 0x85, 0x28, 0x5A, 0x38, 0x5B, 0x08, 0x84, 0x98, 0x7C, 0x98, 0x82, 0x38, 0x5A, 0x58, 0x28, 0x00, 0x00, 0x88, 0x02, 0x00, 0x10, 0x08, 0x00, 0x00, 0x91, 0x08, 0x00, 0x70, 0x38, 0x10, 0x04, 0x85, 0x82, 0xA0, 0x00, 0x00, 0x00, 0x00, 0x83, 0x41, 0x40, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x50, 0x00, 0x00, 0x00, 0x81, 0x40, 0x20, 0x00, 0x00, 0x18, 0x00, 0x06, 0x00, 0x00, 0x00, 0x00, 0x00, 0x06, 0x85, 0x82, 0x20, 0x20, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x84, 0x62, 0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xF0, 0x07, 0x00, 0x00, 0x7F, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x33, 0x2E, 0x8F, 0x20, 0xF1, 0xAB, 0x03, 0x00, 0x20, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x0F, 0x00, 0x0F, 0x00, 0xCF, 0x8C, 0xCB, 0x23, 0x68, 0xFC, 0xEA, 0x00, 0x00, 0x08, 0x00, 0x80, 0x00, 0x00, 0x08, 0xC0, 0x03, 0xC0, 0x03, 0xC0, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x1F, 0x21, 0x00, 0x00, 0x00, 0x00, 0x03, 0x00, 0x20, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x0F, 0x00, 0x0F, 0x00, 0xCF, 0x47, 0x28, 0x00, 0x00, 0x00, 0xC0, 0x00, 0x00, 0x08, 0x00, 0x80, 0x00, 0x00, 0x08, 0xC0, 0x03, 0xC0, 0x03, 0xC0, 0x03, 0x70, 0x02, 0x00, 0x70, 0xEA, 0x3A, 0x00, 0x00, 0x06, 0x5E, 0x3E, 0x00, 0x00, 0x02, 0xF0, 0x00, 0xF0, 0x00, 0xF0, 0xE8, 0xA1, 0x02, 0x00, 0x44, 0xB2, 0x06, 0x00, 0x80, 0x00, 0x00, 0x18, 0x78, 0xF9, 0x00, 0x3C, 0x00, 0x3C, 0x00, 0x3C, 0x8B, 0xA2, 0x00, 0x00, 0xE8, 0xAA, 0x03, 0x00, 0x60, 0x95, 0x1F, 0x02, 0x00, 0x20, 0x00, 0x0F, 0x00, 0x0F, 0x00, 0x4F, 0x05, 0x28, 0x00, 0x80, 0x37, 0xEA, 0x00, 0x00, 0x58, 0xE5, 0x87, 0x00, 0x00, 0x08, 0xC0, 0x03, 0xC0, 0x03, 0xC0, 0xD3, 0xA7, 0x0A, 0x00, 0x20, 0x72, 0x31, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x00, 0x02, 0xF0, 0x00, 0xF0, 0x00, 0xF0, 0x14, 0xA0, 0x00, 0x00, 0x00, 0x00, 0x0E, 0x00, 0x80, 0x00, 0x00, 0x08, 0x00, 0x80, 0x00, 0x3C, 0x00, 0x3C, 0x00, 0x3C, 0xC7, 0x69, 0x20, 0x10, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x20, 0x10, 0x00, 0x00, 0x86, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x03, 0x00, 0x20, 0x00, 0x00, 0x02, 0x00, 0x20, 0x00, 0x0F, 0x00, 0x0F, 0x00, 0x0F, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
    private void Start()
    {
        
    }
    void Update()
    {
        if(!start) return;
        if (!OVRInput.Get(OVRInput.Button.Three))
        {
            if(cPressed)
            {
                Debug.Log("Press time:"+ (Time.time - pressedTime).ToString());
                if(Time.time - pressedTime > 2)
                {
                    resetPosition();
                }
            }
            cPressed = false;
        }
        else if (cPressed == false)
        {
            cPressed = true;
            pressedTime = Time.time;
            changeConfigurationState();
        }
        switch (configureState)
        {
            case 1:
                changeAvatarMode();
                break;
            case 2:
                moveAvatar();
                break;
            case 3:
                toggleAvatarFollow();
                break;
            case 4:
                rotateAvatar();
                break;
            case 5:
                scaleAvatar();
                break;
        }
        if (followMode && !grabbing)
        {
            //Vector3 offset = followOffset + cameraObject.transform.position;
            Quaternion rotation = cameraObject.transform.localRotation * Quaternion.Inverse(followRotation);
            remoteAvatar.transform.position = rotation * followOffset + cameraObject.transform.position;
            float rotToApply = Quaternion.ToEulerAngles(rotation * Quaternion.Inverse(followRotationSaved)).y * 57.2957795131f;
            remoteAvatar.transform.Rotate(new Vector3(0,rotToApply,0));
            followRotationSaved = rotation;
        }
        if (remoteRootJoint != null)
        {
            avatarPositionTracker.transform.position = remoteRootJoint.position + remoteRootJoint.rotation * rotationOffset * cylinderOffset * scale[0];
            avatarPositionTracker.transform.rotation = remoteRootJoint.rotation * rotationOffset;
        }
        if (localRootJoint == null || remoteRootJoint == null)
        {
            findnode();
        }
        if (mode == 2)
        {
            Vector3 direction = cameraObject.transform.position - iconObject.transform.position;
            iconObject.transform.rotation = Quaternion.LookRotation(direction);
            iconObject.transform.rotation *= Quaternion.Euler(90,0,0);

            if (speakRingState != isSpeaking)
            {
                iconSpeakingRing.SetActive(isSpeaking);
                speakRingState = isSpeaking;
            }
        }
        if (appMode == networktest.appMode.ai)
        {
            if (TextToSpeach.isThinking)
            {
                if (!loadingObject.activeSelf)
                {
                    loadingObject.SetActive(true);
                }
                Vector3 direction = cameraObject.transform.position - loadingObject.transform.position;
                loadingObject.transform.rotation = Quaternion.LookRotation(direction);
                //loadingObject.transform.rotation *= Quaternion.Euler(90, 0, 0);
            }
            else if (loadingObject.activeSelf)
            {
                loadingObject.SetActive(false);
            }
        }
        
        Vector3 direction2 = TooltipOnAvatar.transform.position - cameraObject.transform.position;
        float distance = Vector3.Magnitude(direction2);
        float tempScale = toolTipScale * distance / scale[0];
        TooltipOnAvatar.transform.localScale = new Vector3(tempScale, tempScale, tempScale);
        TooltipOnAvatar.transform.rotation = Quaternion.LookRotation(direction2);

        if(messangeTimeStamp < WebSocketServerUnity.timestamp)
        {
            receiveMessage();
            messangeTimeStamp = WebSocketServerUnity.timestamp;
        }
    }
    private void updateTooptip()
    {
        switch(configureState)
        {
            case 0:
                TooltipOnAvatar.SetActive(false);
                tooltipTitle.text = "";
                tooltipOnAvatarText.text = "";
                thumbstickTooltip.text = "";
                buttonATooltip.text = "";
                break;
            case 1:
                TooltipOnAvatar.SetActive(true);
                tooltipTitle.text = "Level of Detial";
                tooltipOnAvatarText.text = "\nPress A to switch between \nfullbody,half-body or icon mode.";
                thumbstickTooltip.text = "";
                buttonATooltip.text = "Switch\nMode";
                break;
            case 2:
                tooltipTitle.text = "Position";
                tooltipOnAvatarText.text = "\nPress the trigger on the avatar to grab it,\nor use the thumbstick to adjust distance.";
                thumbstickTooltip.text = "Adjust\nDistance";
                buttonATooltip.text = "";
                break;
            case 3:
                tooltipTitle.text = "Coordination";
                tooltipOnAvatarText.text = "\nPress A to toggle follow mode\nFollow Mode: " + (followMode ? "ON" : "OFF");
                thumbstickTooltip.text = "";
                buttonATooltip.text = "Toggle\nMode";
                break;
            case 4:
                tooltipTitle.text = "Orientation";
                tooltipOnAvatarText.text = "\nUse right thumbstick\nto rotate avatar.";
                thumbstickTooltip.text = "Rotate";
                buttonATooltip.text = "";
                break;
            case 5:
                tooltipTitle.text = "Scale";
                tooltipOnAvatarText.text = "\nUse right thumbstick to change scale of avatar,\nor press A to cycle through presets.";
                thumbstickTooltip.text = "Change\nScale";
                buttonATooltip.text = "Preset";
                break;
        }
    }
    private void changeConfigurationState()
    {
        configureState = (configureState+1) % totalConfigureState;
        switch (configureState)
        {
            case 2:
                rayGrabObject.SetActive(true);
                break;
            case 3:
                rayGrabObject.SetActive(false);
                break;
        }
        updateTooptip();
    }


    private void scaleAvatar()
    {
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickUp))
        {
            ScaleObject(1 + scaleSpeed);
        }
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickDown))
        {
            ScaleObject(1 - scaleSpeed);
        }
        if (OVRInput.Get(OVRInput.Button.One))
        {
            if (aPressed == false)
            {
                aPressed = true;
                sizePresetMode = (sizePresetMode + 1) % 3;
                float inv = sizePreset[sizePresetMode] / scale[0];
                ScaleObject(inv);
            }
        }
        else
        {
            aPressed = false;
        }
        void ScaleObject(float scaleChange)
        {
            Vector3 originOffset = remoteAvatar.transform.localRotation * remoteRootJoint.localPosition * scale[0];
            scale = remoteAvatar.transform.localScale * scaleChange;
            Vector3 newOffset = remoteAvatar.transform.localRotation * remoteRootJoint.localPosition * scale[0];

            remoteAvatar.transform.position -= newOffset;
            remoteAvatar.transform.position += originOffset;
            remoteAvatar.transform.localScale = scale;
        }
    }
    private void moveAvatar()
    {
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickUp))
        {
            MoveObject(moveSpeed);
        }
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickDown))
        {
            MoveObject(-moveSpeed);
        }
        void MoveObject(float moveChange)
        {
            if((avatarPositionTracker.transform.position - cameraObject.transform.position).sqrMagnitude < 0.01)
            {
                return;
            }
            Vector3 moveDirection = Vector3.Normalize(avatarPositionTracker.transform.position - cameraObject.transform.position); // ®g½u¤è¦V
            Vector3 newPosition = remoteAvatar.transform.position + moveDirection * moveChange;
            remoteAvatar.transform.position = newPosition;
            updateFollowOffset();
        }
    }
    private void rotateAvatar()
    {
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickLeft))
        {
            RotateObject(Quaternion.Euler(0, rotateSpeed, 0));
        }
        if (OVRInput.Get(OVRInput.Button.SecondaryThumbstickRight))
        {
            RotateObject(Quaternion.Euler(0, -rotateSpeed, 0));
        }
    }
    private void RotateObject(Quaternion rotateChange)
    {
        Vector3 avatarOffset = remoteAvatar.transform.localRotation * remoteRootJoint.localPosition * scale[0];
        //avatarOffset.y = 0;
        remoteAvatar.transform.position += avatarOffset;
        avatarOffset = rotateChange * avatarOffset;
        remoteAvatar.transform.position -= avatarOffset;
        remoteAvatar.transform.Rotate(rotateChange.eulerAngles);
        Quaternion initialRotation = remoteAvatar.transform.localRotation;
        initialRotation.x = initialRotation.z = 0;
        remoteAvatar.transform.localRotation = initialRotation;
    }
    private void changeAvatarMode()
    {
        if (!OVRInput.Get(OVRInput.Button.One))
        {
            aPressed = false;
        }
        else
        {
            if (!aPressed)
            {
                aPressed = true;
                mode = (mode + 1) % 3;
                ApplyMode();
            }
        }
        void ApplyMode()
        {
            switch (mode)
            {
                case 0:
                    lowerBodyHider.SetActive(false);
                    iconObject.SetActive(false);
                    remoteAvatar.Hidden = false;
                    break;
                case 1:
                    lowerBodyHider.SetActive(true);
                    break;
                case 2:
                    remoteAvatar.Hidden = true;
                    lowerBodyHider.SetActive(false);
                    iconObject.SetActive(true);
                    break;
            }
        }
    }
    int set = 0;
    private void toggleAvatarFollow()
    {
        if (!OVRInput.Get(OVRInput.Button.One))
        {
            aPressed = false;
        }
        else
        {
            if (aPressed == false)
            {
                //changeAvatar(set++);
                //GameObject temp =  Instantiate(prefab, transform);
                //OvrAvatarEntity tempAvatar = temp.GetComponent<OvrAvatarEntity>();
                //tempAvatar.ApplyMaterial();
                aPressed = true;
                followMode = !followMode;
                if (followMode)
                {
                    updateFollowOffset();
                }
                updateTooptip();


            }
        }
    }
    private Vector3 posBuffer;
    private Quaternion rotBuffer;
    private bool isRecording;
    private bool speakRingState;
    public bool isSpeaking;

    public void changeAvatar(int preset,SampleAvatarEntity avatar)
    {
        SampleAvatarConfig config = avatar.GetAvatarConfig();
        AssetData asset = new AssetData()
        {
            source = OvrAvatarEntity.AssetSource.Zip,
            path = preset.ToString(),
        };
        config.Assets[0] = asset;
        posBuffer = avatar.transform.position;
        rotBuffer = avatar.transform.rotation;
        avatar.ApplyConfig(config, true);
    }
    public void avatarInit()
    {
        remoteAvatar.transform.position = posBuffer;
        remoteAvatar.transform.localScale = scale;
        remoteAvatar.transform.rotation = rotBuffer;
        remoteAvatar.ApplyStreamData(idleData);
    }
    private void updateFollowOffset()
    {
        followOffset = remoteAvatar.transform.position - cameraObject.transform.position;
        followRotation = cameraObject.transform.localRotation;
        followRotationSaved = Quaternion.Euler(0, 0, 0);
    }
    public void onGrab()
    {
        grabbing = true;
    }
    public void OnRelease()
    {
        Invoke("ResetRotation", 0.1f);
    }
    public void ResetRotation()
    {
        updateFollowOffset();
        grabbing = false;
        Quaternion initialRotation = remoteAvatar.transform.localRotation;
        initialRotation.x = initialRotation.z = 0;
        Vector3 initialPosition = remoteRootJoint.position;
        remoteAvatar.transform.localRotation = initialRotation;
        remoteAvatar.transform.position += initialPosition - remoteRootJoint.position;
    }
    public void findnode()
    {
        if(localRootJoint == null) localRootJoint = localAvatar.GetSkeletonTransform(ovrAvatar2JointType.Hips);
        if (remoteRootJoint == null) remoteRootJoint = remoteAvatar.GetSkeletonTransform(ovrAvatar2JointType.Hips);
    }
    public void receiveMessage()
    {
        if (appMode == networktest.appMode.human || appMode == networktest.appMode.ai)
        {
            if (WebSocketServerUnity.latestMessage == "2,button,1" || WebSocketServerUnity.latestMessage == "1,button,1")
            {
                while (configureState > 0)
                {
                    changeConfigurationState();
                }
                recordPlayer.playNext();
            }
            else if (WebSocketServerUnity.latestMessage == "2,button,2" || WebSocketServerUnity.latestMessage == "1,button,2")
                recordPlayer.prepareForNext();
            else if (WebSocketServerUnity.latestMessage == "2,button,3" || WebSocketServerUnity.latestMessage == "1,button,3")
                recordPlayer.prepareForNext();
            else if (WebSocketServerUnity.latestMessage == "2,button,4" || WebSocketServerUnity.latestMessage == "1,button,4")
                recordPlayer.playExhibit(0);
            else if (WebSocketServerUnity.latestMessage == "2,button,5" || WebSocketServerUnity.latestMessage == "1,button,5")
                recordPlayer.playExhibit(1);
            else if (WebSocketServerUnity.latestMessage == "2,button,6" || WebSocketServerUnity.latestMessage == "1,button,6")
                recordPlayer.playExhibit(2);
        }
        if (appMode == networktest.appMode.remote)
        {
            if (WebSocketServerUnity.latestMessage == "2,button,1" || WebSocketServerUnity.latestMessage == "1,button,1")
                recordPlayer.StartRocord();
            else if (WebSocketServerUnity.latestMessage == "2,button,2" || WebSocketServerUnity.latestMessage == "1,button,2")
                recordPlayer.StopRocord();
            else if (WebSocketServerUnity.latestMessage == "2,button,3" || WebSocketServerUnity.latestMessage == "1,button,3")
                recordPlayer.nextText();
        }

    }

    public void ready(networktest.appMode mode)
    {
        Debug.Log("appmode: " + mode);
        appMode = mode;
        remoteAvatar = remoteAvatarObject.GetComponent<SampleAvatarEntity>();
        if (remoteAvatar == null) Debug.LogError("Can't find remoteAvatar");

        avatarPositionTracker = remoteAvatarObject.GetNamedChild("AvatarPosition");
        if (avatarPositionTracker == null) Debug.LogError("Can't find avatarPositionTracker");

        lowerBodyHider = avatarPositionTracker.GetNamedChild("LowerBodyHider");
        lowerBodyHider.SetActive(false);
        if (lowerBodyHider == null) Debug.LogError("Can't find lowerBodyHider");

        iconObject = avatarPositionTracker.GetNamedChild("Icon");
        if (iconObject == null) Debug.LogError("Can't find iconObject");
        iconSpeakingRing = iconObject.GetNamedChild("SpeakRing");
        if (iconSpeakingRing == null) Debug.LogError("Can't find iconSpeakingRing");
        iconSpeakingRing.SetActive(false);
        iconObject.SetActive(false);

        rayGrabObject = remoteAvatarObject.GetNamedChild("ISDK_RayGrabInteraction");
        if (rayGrabObject == null) Debug.LogError("Can't find rayGrabObject");
        rayGrabObject.SetActive(false);

        TooltipOnAvatar = avatarPositionTracker.GetNamedChild("Tooltip");
        if (TooltipOnAvatar == null) Debug.LogError("Can't find TooltipOnAvatar");
        TooltipOnAvatar.SetActive(false);

        tooltipOnAvatarText = TooltipOnAvatar.GetNamedChild("Text").GetComponent<TextMesh>();
        if (tooltipOnAvatarText == null) Debug.LogError("Can't find tooltipOnAvatarText");

        tooltipTitle = TooltipOnAvatar.GetNamedChild("Title").GetComponent<TextMesh>();
        if (tooltipTitle == null) Debug.LogError("Can't find tooltipTitle");

        scale = remoteAvatar.transform.localScale;
        remoteAvatar.ApplyStreamData(idleData);
        if (mode == networktest.appMode.human)
        {
            //voiceConnectionManager.joinVoiceChat();
        }
        if (mode == networktest.appMode.ai)
        {
            recordTooltip.SetActive(true);
            recordTooltip.GetComponent<TextMesh>().text = "Record";
            //gpt.testingPlay();
            loadingObject = avatarPositionTracker.GetNamedChild("Loading");
            if (loadingObject == null) Debug.LogError("Can't find loadingObject");
            loadingObject.SetActive(false);
        }
        if (mode == networktest.appMode.remote)
        {
            recordTooltip.SetActive(true);
            recordTooltip.GetComponent<TextMesh>().text = "...";
            tooltipRemote.SetActive(true);
        }
        start = true;
    }
    private void resetPosition()
    {
        Debug.Log("Resetting Position");
        Quaternion rotation = cameraObject.transform.localRotation;
        remoteAvatar.transform.position = rotation * new Vector3(0,1,10) + cameraObject.transform.position;
    }
}
