using UnityEngine;
using System.Collections.Generic;
using Oculus.Avatar2;
using static networktest;
using static Oculus.Avatar2.OvrAvatarEntity;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.IO;
using System;
using Photon.Voice;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Receiver.Primitives;

public class TransformRecorder : MonoBehaviour
{
    public ScaleInteractable manager;
    public SampleAvatarEntity mirrotAvatar, coolPlayBackAvatar;
    public Transform[] targets;
    public Transform[] playBackTarget;
    public TransformRecording recordingAsset;
    public List<TransformRecording> playbackAssetList;
    public List<AudioClip> audioClipList;
    public AudioSource audioSource;
    public gptTest gpt;
    public bool isRecording = false;
    public bool isPlayback = false;
    private bool isPressed = false;
    private bool isPressed2 = false;
    private bool debug = false;
    public StreamLOD lod = StreamLOD.Low;
    public int playBackIndex;
    private int assetPlaying = 0;
    private AudioClip micClip;
    public AudioSource recordAudioSource;
    private float recordStartTime;
    private float playbackStartTime;
    float recordInterval = 0.1f; // 每 0.1 秒取一次
    float nextRecordTime = 0f;
    void Update()
    {
        if (mode == appMode.remote)
        {
            if (!OVRInput.Get(OVRInput.Button.Four))
            {
                if(isPressed)
                {
                    isPressed = false;
                    StopRocord();
                }
            }
            else if (!isPressed)
            {
                StartRocord();
                isPressed = true;
            }
        }

        if (debug)
        {
            if (!OVRInput.Get(OVRInput.Button.Two))
            {
                isPressed2 = false;
            }
            else if (!isPressed2 && !isPlayback)
            {
                //manager.changeAvatar(mode == appMode.human ? 14 : 9, coolPlayBackAvatar);
                //isPlayback = true;
                isPressed2 = true;
                playNext();
            }

            if (OVRInput.Get(OVRInput.Button.One))
            {
                prepareForNext();
            }
        }

        if (isRecording && Time.time >= nextRecordTime)
        {
            var frame = new TransformRecording.FrameData();
            frame.positions = new Vector3[3];
            frame.rotations = new Quaternion[3];

            for (int i = 0; i < 3; i++)
            {
                frame.positions[i] = targets[i].position;
                frame.rotations[i] = targets[i].rotation;
            }

            frame.data = mirrotAvatar.RecordStreamData(lod);
            frame.timestamp = Time.time - recordStartTime;
            recordingAsset.frames.Add(frame);
            nextRecordTime = Time.time + recordInterval;
        }

        if (isPlayback)
        {
            if (assetPlaying >= playbackAssetList.Count)
                return;

            var asset = playbackAssetList[assetPlaying];
            if (playBackIndex >= asset.frames.Count)
            {
                isPlayback = false;
                assetPlaying++;
                playBackIndex = 0;
                manager.isSpeaking = false;
                return;
            }

            float elapsedTime = Time.time - playbackStartTime;
            while(elapsedTime >= asset.frames[playBackIndex].timestamp)
            {
                coolPlayBackAvatar.ApplyStreamData(asset.frames[playBackIndex].data);
                playBackIndex++;
            }
            
        }
    }
    
    public void prepareForNext()
    {
        coolPlayBackAvatar.ApplyStreamData(playbackAssetList[assetPlaying].frames[playBackIndex].data);
    }
    private float delayed_time = 1f;
    public void playNext()
    {
        Debug.Log("Play Next intro");
        if (manager.appMode == appMode.human)
        {
            manager.changeAvatar(9, coolPlayBackAvatar);
            isPlayback = true;
            playbackStartTime = Time.time;
            audioSource.clip = audioClipList[assetPlaying];
            Invoke(nameof(delayed_play), delayed_time);
            manager.isSpeaking = true;
        }
        else if (manager.appMode == appMode.ai)
        {
            gpt.playNext();
        }
    }
    public void playExhibit(int i)
    {
        if (manager.appMode == appMode.human)
        {
            manager.changeAvatar(9, coolPlayBackAvatar);
            isPlayback = true;
            playbackStartTime = Time.time;
            assetPlaying = i * 4;
            audioSource.clip = audioClipList[assetPlaying];
            Invoke(nameof(delayed_play), delayed_time);
            manager.isSpeaking = true;
        }
        else if (manager.appMode == appMode.ai)
        {
            gpt.playExhibit(i);
        }
    }
    private void delayed_play()
    {
        audioSource.Play();
    }

    private void SaveNSend(string filename, AudioClip clip)
    {
        if (!filename.ToLower().EndsWith(".wav"))
        {
            filename += ".wav";
        }

        var filepath = Path.Combine(Application.persistentDataPath, filename);

        // Make sure directory exists if user is saving to sub dir.
        Directory.CreateDirectory(Path.GetDirectoryName(filepath) ?? string.Empty);

        using (var memoryStream = CreateEmpty())
        {
            ConvertAndWrite(memoryStream, clip);
            WriteHeader(memoryStream, clip);

            byte[] data = memoryStream.GetBuffer();
            File.WriteAllBytes(filepath, data);
        }
    }
    private MemoryStream CreateEmpty()
    {
        var memoryStream = new MemoryStream();
        byte emptyByte = new byte();

        for (int i = 0; i < 44; i++) //preparing the header
        {
            memoryStream.WriteByte(emptyByte);
        }

        return memoryStream;
    }
    private void ConvertAndWrite(MemoryStream memoryStream, AudioClip clip)
    {
        var samples = new float[clip.samples];

        clip.GetData(samples, 0);

        Int16[] intData = new Int16[samples.Length];
        //converting in 2 float[] steps to Int16[], //then Int16[] to Byte[]

        Byte[] bytesData = new Byte[samples.Length * 2];
        //bytesData array is twice the size of
        //dataSource array because a float converted in Int16 is 2 bytes.

        int rescaleFactor = 32767; //to convert float to Int16

        for (int i = 0; i < samples.Length; i++)
        {
            intData[i] = (short)(samples[i] * rescaleFactor);
            Byte[] byteArr = BitConverter.GetBytes(intData[i]);
            byteArr.CopyTo(bytesData, i * 2);
        }

        memoryStream.Write(bytesData, 0, bytesData.Length);
    }

    private void WriteHeader(MemoryStream memoryStream, AudioClip clip)
    {

        var hz = clip.frequency;
        var channels = clip.channels;
        var samples = clip.samples;

        memoryStream.Seek(0, SeekOrigin.Begin);

        Byte[] riff = System.Text.Encoding.UTF8.GetBytes("RIFF");
        memoryStream.Write(riff, 0, 4);

        Byte[] chunkSize = BitConverter.GetBytes(memoryStream.Length - 8);
        memoryStream.Write(chunkSize, 0, 4);

        Byte[] wave = System.Text.Encoding.UTF8.GetBytes("WAVE");
        memoryStream.Write(wave, 0, 4);

        Byte[] fmt = System.Text.Encoding.UTF8.GetBytes("fmt ");
        memoryStream.Write(fmt, 0, 4);

        Byte[] subChunk1 = BitConverter.GetBytes(16);
        memoryStream.Write(subChunk1, 0, 4);

        // UInt16 two = 2;
        UInt16 one = 1;

        Byte[] audioFormat = BitConverter.GetBytes(one);
        memoryStream.Write(audioFormat, 0, 2);

        Byte[] numChannels = BitConverter.GetBytes(channels);
        memoryStream.Write(numChannels, 0, 2);

        Byte[] sampleRate = BitConverter.GetBytes(hz);
        memoryStream.Write(sampleRate, 0, 4);

        Byte[]
            byteRate = BitConverter.GetBytes(hz * channels *
                                             2); // sampleRate * bytesPerSample*number of channels, here 44100*2*2
        memoryStream.Write(byteRate, 0, 4);

        UInt16 blockAlign = (ushort)(channels * 2);
        memoryStream.Write(BitConverter.GetBytes(blockAlign), 0, 2);

        UInt16 bps = 16;
        Byte[] bitsPerSample = BitConverter.GetBytes(bps);
        memoryStream.Write(bitsPerSample, 0, 2);

        Byte[] datastring = System.Text.Encoding.UTF8.GetBytes("data");
        memoryStream.Write(datastring, 0, 4);

        Byte[] subChunk2 = BitConverter.GetBytes(samples * channels * 2);
        memoryStream.Write(subChunk2, 0, 4);
    }
    public void StartRocord()
    {
        Debug.Log("Start Recording");
        //micClip = Microphone.Start(Microphone.devices[0], false, 300, 44100);
        recordAudioSource.clip = Microphone.Start(Microphone.devices[0], false, 300, 44100);
        Invoke(nameof(delayed_play2), delayed_time);
        recordingAsset.frames.Clear();
        recordStartTime = Time.time;
        isRecording = true;
    }
    private void delayed_play2()
    {
        recordAudioSource.Play();
    }
    public void StopRocord()
    {
        Debug.Log("Stop Recording");
        isRecording = false;
        Microphone.End(null);
        recordAudioSource.Stop();
        SaveNSend("output.wav", recordAudioSource.clip);
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(recordingAsset);
        UnityEditor.AssetDatabase.SaveAssets();
#endif
    }
    public int textIndex = 0;
    public TextMesh textMesh;
    private string[] texts1 =
    {
        "我們面前，擺放著三種常見又各具you特色的觀葉植物。\r\n" +
            "待會介紹會依照它們從左到右的順序來進行，邀請大家觀察這些植物的特別之處。",

        "最左邊的是玉露。它的葉子晶瑩剔透，" +
            "像一顆顆小玻璃球，葉尖甚至能透光。" +
            "\r\n這是因為葉片頂端有透明的「窗」，能讓光線穿透葉肉，幫助光合作用，" +
            "\r\n所以即使在光線較弱的環境中，它也能健康生長。\r\n" +
            "玉露原產於南非的乾燥地區，為了適應沙漠環境而形成這樣的特殊外觀，\r\n" +
            "因此被愛好者視為極具觀賞價值的「多肉寶石」。",
        
        "中間的是仙人球。它全身的「刺」其實是退化的葉子，" +
            "\r\n這樣的構造能減少水分蒸發，也能保護自己不被動物咬。" +
            "仙人球原產於美洲的乾燥地區，\r\n圓滾滾的莖部可以儲存大量水分，" +
            "這正是它能在沙漠中生存的祕訣。\r\n" +
            "因為造型多變、又耐旱、好照顧，" +
            "仙人球成了全世界最受歡迎的多肉植物之一，\r\n也常被當作堅韌生命力的象徵。",
       
        "最右邊的是十二之捲。" +
            "它屬於瓦苇屬，葉子通常是硬挺的三角形，\r\n" +
            "上面帶有條紋或斑點，看起來就像一株小巧又精緻的藝術品。" +
            "十二之捲原產於南非，\r\n" +
            "生長在日照強、乾燥的環境中，" +
            "所以葉片質地厚實，能有效儲水。\r\n" +
            "因為外型緊緻又優雅，而且很好照顧，\r\n它常被擺放在辦公桌或室內的小角落，" +
            "是很受歡迎的迷你觀葉植物。"
    };
    private string[] texts2 =
    {
        "請先看向最左邊的第一張圖卡。現在您看到的，是玉山佛甲草——台灣特有的高山植物。\r\n牠只生長在海拔兩千五百公尺以上的山區，常出現在陽光充足、岩石裸露的坡(bo)面上。\r\n雖然環境乾燥又貧瘠(ji)，玉山佛甲草卻能緊貼地面生長，形成一層層鮮黃色的花毯(tan)。\r\n每到春夏，牠們同時開花，金黃色的小花在岩坡間閃耀，就像陽光灑落山巒(ruan)。\r\n這樣的景象，不只是高山上的一道風景，也展現出生命在嚴峻環境中頑強綻放的力量。",
        "接下來請看向第二張圖卡。這張近距離的畫面，是玉山佛甲草的葉片。\r\n牠的葉子短小、肥厚，長度大約只有半公分到一公分，\r\n呈橢圓或卵圓形，表面光滑帶著淡淡的光澤。\r\n這些葉片緊密地螺旋排列在莖上，像一層層綠色的小鱗片。\r\n這樣的構造能幫助植物儲存水分、減少蒸散，是玉山佛甲草在乾燥、\r\n高風的高山環境中生存的重要祕訣。\r\n當陽光照射時，葉面會反射出淡淡的亮光，看起來像是覆上一層露珠，\r\n也讓整株植物在岩縫中顯得格外鮮明。",
        "請看向第三張圖卡。這張圖呈現的是玉山佛甲草的花朵特寫。\r\n牠的花在春夏之間盛開。花瓣呈鮮亮的黃色，每朵花有五枚花瓣，\r\n展開時像一顆顆小星星，因此常被稱作「高山的金色星光」。\r\n花朵多聚集在枝條頂端，形成緊密的花序。\r\n當整株植物開滿花時，葉片幾乎被金黃覆蓋，整片岩坡彷彿被陽光點亮。",
        "最後請看向第四張圖卡。這張圖顯示的是玉山佛甲草的果實與種子。\r\n花期結束後，花朵逐漸枯乾，頂端形成細長的蓇(gu)葖(tu)果。\r\n果實成熟時會轉為淡紅或紅褐色，之後沿縱向裂開，釋出細小的種子。\r\n這些種子輕盈細小，能隨風或雨水散布，落入岩縫或碎石堆中。\r\n只要環境濕度與光線適合，就能發芽生長，形成新的植株。\r\n這樣的繁殖方式，使玉山佛甲草能在高山貧瘠(ji)、\r\n氣候嚴峻的環境中穩定分布，也讓牠成為高山岩地上常見的植物之一。"
    };
    private string[] texts =
    {
        "我們現在要介紹的是一株生活在台灣最南端海岸上的特別植物。" +
            "\r\n牠的名字叫做鵝鑾(luan)鼻燈籠草，屬於景天科的多肉植物。\r\n牠是台灣特有種，全世界只有台灣南部海岸能看到。\r\n名稱裡的「鵝鑾(luan)鼻」，" +
            "就是因為最早在恆春半島的鵝鑾(luan)鼻地區被發現；\r\n而「燈籠草」則來自牠鼓起的小花形狀，看起來像一盞盞小燈籠。\r\n這是一種生命力很強的植物，" +
            "即使在乾燥、炎熱、風大的海邊岩縫中，也能頑強生長。",
        "鵝鑾(luan)鼻燈籠草主要分布在恆春半島與高雄沿海的珊瑚礁岩地。\r\n這些地方陽光強、排水快、海風大，" +
            "對多數植物來說都很難生存，\r\n但對牠來說，卻是再適合不過的環境。\r\n牠利用厚實的葉片lai儲存水分，" +
            "在乾季裡也能維持生機。\r\n即使冬季的東北季風帶來強烈de鹽霧，或夏天烈日直曬，\r\n牠仍緊緊附著在岩縫中，展現出驚人的環境適應力。\r\n" +
            "正因如此，牠常被視為台灣南端海岸植物中，最具代表性的「岩地勇者」。",
        "接下來，我們來看看鵝鑾(luan)鼻燈籠草的外型特徵。\r\n" +
            "牠整株矮小，貼著岩面生長，通常不超過十公分高。\r\n葉片對生排列，厚實多肉，形狀像小匙子或倒卵形，摸起來滑順又有彈性。" +
            "\r\n在強烈日照下，葉色會從翠綠轉為紫紅或帶黑色調，\r\n這是牠為了減少陽光吸收、保護自己的一種方式。\r\n" +
            "每到秋冬之際，牠會在枝條頂端開出一串亮黃色的小花，花冠鼓起，像一盞盞細小的燈籠。\r\n" +
            "當陽光灑在這些花朵上，整株植物會閃著金色的光澤，\r\n讓荒涼的岩坡看起來多了一份生命的溫度。",
        "鵝鑾(luan)鼻燈籠草的分布非常有限，只出現在台灣南端少數海岸的珊瑚礁岩上。\r\n牠依靠厚實的葉片儲水，在乾旱與強風中依然能生長，但族群數量一直不多。\r\n" +
            "近年來因海岸開發與觀光干擾，棲地受到破壞，使牠面臨減少的危機。\r\n" +
            "目前被列為易危等級，並由研究單位進行復育與保種。\r\n這株小小的植物，也提醒我們珍惜海岸生態中每一份微小而堅強的生命。"
    };
    public void nextText()
    {
        textMesh.text = texts[textIndex];
        textIndex++;
    }
}