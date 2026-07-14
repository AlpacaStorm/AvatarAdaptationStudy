using OpenAI;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class gptTest : MonoBehaviour
{
    private OpenAIApi openai;
    private List<ChatMessage> messages;
    public TextToSpeach TextToSpeach;
    public bool aiMode;
    private int exhibitIndex = -1;
    private int paragraphIndex;
    private string[,] aiIntros =
    {
        {
            "我們面前，擺放著三種常見又各具特色的觀葉植物。待會的介紹，會依照它們從左到右的順序來進行，邀請大家觀察這些植物的特別之處。\r\n\r\n" + 
            "從最左邊開始，我們看到的是黃金葛，一種常見的觀葉植物。\r\n我想先問大家一個問題：仔細觀察它的葉片，和一般常見的藤蔓植物相比，哪裡最特別呢？",
            "它原本是生長在熱帶森林裡的攀緣藤本植物，會利用氣生根附著在樹幹或岩石上。由於適應力強、繁殖容易，人們常把它用來綠化和裝飾空間，也因為這樣，成為室內園藝裡最常見的植物之一。\r\n\r\n把視線移到中間，可以看到另一種十分有特色的觀葉植物──龜背芋。\r\n當你看著它那些葉子時，會發現有些裂縫和孔洞，你覺得這樣的葉形有什麼特別的意義呢？",
            "同時也能讓下方的光線透過葉片縫隙，照射到更低層的植株。龜背芋原產於中南美洲的熱帶雨林，會攀附在大樹上向上生長，展開一片片寬大的葉子捕捉陽光。因為外型獨特，它在室內園藝和花藝設計中都十分受歡迎，甚至成為許多裝飾圖案與文化符號的靈感來源。\r\n\r\n最後，把目光移到最右邊，我們看到的是台灣山區常見的蕨類植物──山蘇。\r\n仔細看看它那一整片完整的葉子，和一般羽狀分裂的蕨類相比，有什麼不同呢？",
            "它常生長在台灣中低海拔的潮濕山谷或溪谷岩壁上，葉叢從岩縫或樹幹間成束伸展。除了觀賞價值，山蘇還有特殊的文化連結──嫩葉是原住民族與民間常見的食材，被稱為「山菜中的皇后」。因此，山蘇不只是生態環境中的蕨類代表，也是自然與人類生活緊密連結的一部分。",
            "",
        },
        {
            "各位好，今天我們要認識的是台灣森林裡兩種珍貴的樹木——台灣紅檜和台灣扁柏。牠們雖然同屬檜木，但在生長環境上卻有明顯差異。\r\n\r\n我想先問大家一個問題：為什麼紅檜和扁柏會有不同的分布高度呢？",
            "紅檜大多分布在海拔一千兩百到兩千一百公尺之間，常見於坡中或溪谷這類濕氣重、土層較深的地方，即使土壤養分不足，它仍能生長。而扁柏的分布更高，大約在一千五百到兩千六百公尺之間，特別常見於山稜或坡頂。這些地方土層較淺、排水良好，環境偏乾爽，扁柏在這樣的條件下更有優勢。\r\n\r\n因此，在同一座山裡，紅檜往往聚集在濕潤低坡或谷地，而扁柏則出現在乾燥的坡面與稜線。這樣的分化，讓我們在短短的登山路程中，就能經歷從紅檜林到扁柏林的明顯轉變，體驗兩種不同的森林景觀。\r\n\r\n接下來，讓我們把注意力放在樹皮上。台灣紅檜和台灣扁柏雖然同屬檜木，但牠們的樹皮有相當明顯的差別。\r\n\r\n你覺得，哪一種樹的樹皮比較容易一片片剝落呢？",
            "而扁柏的樹皮顏色則較深，帶有灰褐色，紋理細長，通常沿著樹幹垂直延伸，不容易大面積剝落。\r\n\r\n在森林裡，這樣的特徵很有用，因為只要靠近觀察樹幹，就能很快分辨出眼前的是紅檜還是扁柏。對研究者或登山愛好者來說，這是一個最直觀的識別方式。\r\n\r\n現在，我們來看看葉子的比較圖卡。左邊是紅檜，右邊是扁柏。\r\n\r\n你覺得，這兩種葉子看起來最大的差別是什麼呢？",
            "而扁柏的葉子則展開得比較扁平，整個枝條看起來像層層疊疊的小扇子。這個差異非常直觀，所以只要抬頭觀察枝葉，就能清楚分辨是紅檜還是扁柏。\r\n\r\n最後，我們來看看毬果的比較圖卡。左邊是紅檜，右邊是扁柏。\r\n\r\n這兩種毬果在大小和形狀上，有哪些差異呢？",
            "鱗片只有六到八枚，邊緣常帶有小突起，頂端還有比較尖銳的突尖。成熟後呈紅褐色，整體看起來小巧而輕盈。相較之下，扁柏的毬果大一些，大約八到十二公釐，鱗片數也更多，可以有八到十二枚。它們的鱗片表面較為平滑，突尖比較圓鈍，整體外觀圓潤飽滿。成熟時的顏色偏褐色或暗褐色，質地厚實。\r\n\r\n因此，如果在山林裡撿到一顆小型、尖突明顯的毬果，通常就是紅檜；若看到體型更大、鱗片數更多而且外觀圓潤的毬果，那多半就是扁柏。這是一個相當可靠的辨識特徵。",
        },
        {
            "今天要介紹的，是台灣特有的高山百合。\r\n當你看見這樣一朵盛開的白色花朵時，你會聯想到什麼樣的感覺或意象呢？",
            "盛開時花朵純白、喇叭狀綻放，象徵著純潔與堅韌。因為花姿優雅又大方，長久以來都被視為最能代表台灣山野的花卉之一。\r\n\r\n接下來，我們要談的是台灣百合的生長環境。\r\n你曾經在山坡或海邊，看過野生的台灣百合嗎？\r\n",
            "常常在陽光充足、排水良好的環境中成片綻放。無論是高山的草原，還是臨海的岩坡，都能看見它挺立在風中。這樣的適應力，讓台灣百合不只侷限於單一環境，而是成為從山到海都能遇見的美麗花卉。\r\n\r\n現在，我們要更仔細看看台灣百合的外型。\r\n當你看著這朵盛開的百合時，最先吸引你注意的是哪個部分呢？",
            "喉部常帶有些微的紫紅或淡黃色條紋，增添細緻的層次感。它的花朵比許多園藝百合更細長，花姿高雅清麗。加上深綠色的線形葉片陪襯，使整株植物展現出清新脫俗的氣質，也因此成為台灣山野間最具代表性的自然之花。\r\n\r\n最後，讓我們來談談台灣百合所承載的文化意涵。\r\n你覺得一朵潔白的花，在台灣人的心中，會象徵著什麼樣的情感呢？",
            "它常常在荒野或岩壁間頑強綻放，代表著生命力與不屈的精神。許多地方會將台灣百合視為地方的象徵花卉，也出現在詩歌與藝術創作之中。對原住民族而言，這樣的花朵更帶有傳統與土地的連結，成為族群文化的一部分。正因為它兼具自然之美與精神象徵，台灣百合被譽為「台灣之花」，是連結生態與文化的重要符號。"
        }
    };
    private string[] debugIntros =
    {
        
    };
    private string[,] questions =
    {
        {
            "仔細觀察它的葉片，和一般常見的藤蔓植物相比，哪裡最特別呢？",
            "當你看著它那些葉子時，會發現有些裂縫和孔洞，你覺得這樣的葉形有什麼特別的意義呢？",
            "仔細看看它那一整片完整的葉子，和一般羽狀分裂的蕨類相比，有什麼不同呢？",
            ""
        },
        {
            "為什麼紅檜和扁柏會有不同的分布高度呢？",
            "你覺得，哪一種樹的樹皮比較容易一片片剝落呢？",
            "你覺得，這兩種葉子看起來最大的差別是什麼呢？",
            "這兩種毬果在大小和形狀上，有哪些差異呢？"
        },
        {
            "當你看見這樣一朵盛開的白色花朵時，你會聯想到什麼樣的感覺或意象呢？",
            "你曾經在山坡或海邊，看過野生的台灣百合嗎？",
            "當你看著這朵盛開的百合時，最先吸引你注意的是哪個部分呢？",
            "你覺得一朵潔白的花，在台灣人的心中，會象徵著什麼樣的情感呢？"
        }
    };
    private string[,] next_intro_start =
    {
        {
            "黃金葛的葉子帶有黃綠相間的斑紋，這是因為葉綠素分布不均勻，讓它在光線下呈現獨特的色彩變化。",
            "龜背芋的葉片常常裂開，甚至帶有天然的孔洞，這樣的形態在野外有助於減少強風吹襲時的阻力，",
            "山蘇的葉子並不像多數蕨類那樣細碎，而是呈現完整的披針形，表面光滑有光澤，成株葉片甚至可以長達一公尺以上。",
            ""
        },
        {
            "其實原因和牠們對水分與土壤條件的適應有關。",
            "紅檜的樹皮顏色偏紅棕色，經常會成片地剝落，看起來像一層層薄薄的紙片脫落下來。",
            "紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上；",
            "紅檜的毬果體型偏小，大約六到九公釐，外觀緊密，"
        },
        {
            "台灣百合是生長在台灣山野的野生百合，",
            "台灣百合主要分布在台灣中低海拔的山坡、草地與海岸邊緣，",
            "台灣百合的花朵呈現純白色的喇叭狀，花瓣優雅地向外舒展，",
            "台灣百合因為外型純淨，被視為堅韌與希望的象徵。"
        }
    };
    // Start is called before the first frame update
    void Start()
    {
        openai = new OpenAIApi("");
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void testingPlay()
    {
        TextToSpeach.toSpeach(aiIntros[0,0]);
    }

    public void playNext()
    {
        if (exhibitIndex < 0 || paragraphIndex >= 4 || aiIntros[exhibitIndex, paragraphIndex] == "")
        {
            playNextExhibit();
        }
        else
        {
            playNextParagraph("");
        }
    }
    public void playNextExhibit()
    {
        Debug.Log("Ai play next exhibit");
        exhibitIndex++;
        if (exhibitIndex >= 3)
        {
            Debug.Log("No more exhibits!");
            return;
        }
        paragraphIndex = 0;
        string targetToPlay = aiIntros[exhibitIndex, paragraphIndex];
        TextToSpeach.toSpeach(targetToPlay);

        messages = new List<ChatMessage>
        {
            new ChatMessage()
            {
                Role = "system",
                Content = "請根據以下流程，僅生成互動回覆\r\n\r\n你是一位親切且專業的虛擬導覽員，會和聽眾互動。流程如下：\r\n1. 先簡短回應聽者的回答（正向、自然），回答要考慮到與下一段的銜接。\r\n\r\n以下是範例：\r\n\r\n【範例1】  \r\n問題：『哪一種樹的樹皮比較容易一片片剝落呢？』  \r\n聽者回答：『紅檜。』  \r\n下一段的開頭：『紅檜的樹皮顏色偏紅棕色，經常會成片地剝落...』\r\n回覆：『沒錯！紅檜的樹皮確實容易剝落。紅檜的樹皮顏色偏紅棕色，經常會成片地剝落』\r\n\r\n【範例2】  \r\n問題：『這兩種葉子看起來最大的差別是什麼呢？』  \r\n聽者回答：『扁柏的比較展開。』  \r\n下一段的開頭:『紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上...』\r\n回覆：『很好，你觀察得很仔細！扁柏的葉子確實比較展開。那我們再看細節，紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上』\r\n\r\n請依照這個方式繼續生成互動回覆\r\n\r\n# Output Format\r\n\r\n請直接輸出一段互動回覆的句子。"
            }
        };
    }

    public void playExhibit(int i)
    {
        exhibitIndex = i;
        paragraphIndex = 0;
        string targetToPlay = aiIntros[i, paragraphIndex];
        TextToSpeach.toSpeach(targetToPlay);

        messages = new List<ChatMessage>
        {
            new ChatMessage()
            {
                Role = "system",
                Content = "請根據以下流程，僅生成互動回覆\r\n\r\n你是一位親切且專業的虛擬導覽員，會和聽眾互動。流程如下：\r\n1. 先簡短回應聽者的回答（正向、自然），回答要考慮到與下一段的銜接。\r\n\r\n以下是範例：\r\n\r\n【範例1】  \r\n問題：『哪一種樹的樹皮比較容易一片片剝落呢？』  \r\n聽者回答：『紅檜。』  \r\n下一段的開頭：『紅檜的樹皮顏色偏紅棕色，經常會成片地剝落...』\r\n回覆：『沒錯！紅檜的樹皮確實容易剝落。紅檜的樹皮顏色偏紅棕色，經常會成片地剝落』\r\n\r\n【範例2】  \r\n問題：『這兩種葉子看起來最大的差別是什麼呢？』  \r\n聽者回答：『扁柏的比較展開。』  \r\n下一段的開頭:『紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上...』\r\n回覆：『很好，你觀察得很仔細！扁柏的葉子確實比較展開。那我們再看細節，紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上』\r\n\r\n請依照這個方式繼續生成互動回覆\r\n\r\n# Output Format\r\n\r\n請直接輸出一段互動回覆的句子。"
            }
        };
    }

    public void playNextParagraph(string reply)
    {
        Debug.Log("Ai play next paragraph");
        paragraphIndex++;
        if (paragraphIndex >= 5 || aiIntros[exhibitIndex, paragraphIndex] == "")
        {
            Debug.Log("No more paragraph!");
            return;
        }
        string targetToPlay = aiIntros[exhibitIndex, paragraphIndex];
        TextToSpeach.toSpeach(reply+targetToPlay);

        messages = new List<ChatMessage>
        {
            new ChatMessage()
            {
                Role = "system",
                Content = "請根據以下流程，僅生成互動回覆\r\n\r\n你是一位親切且專業的虛擬導覽員，會和聽眾互動。流程如下：\r\n1. 先簡短回應聽者的回答（正向、自然），回答要考慮到與下一段的銜接。\r\n\r\n以下是範例：\r\n\r\n【範例1】  \r\n問題：『哪一種樹的樹皮比較容易一片片剝落呢？』  \r\n聽者回答：『紅檜。』  \r\n下一段的開頭：『紅檜的樹皮顏色偏紅棕色，經常會成片地剝落...』\r\n回覆：『沒錯！紅檜的樹皮確實容易剝落。紅檜的樹皮顏色偏紅棕色，經常會成片地剝落』\r\n\r\n【範例2】  \r\n問題：『這兩種葉子看起來最大的差別是什麼呢？』  \r\n聽者回答：『扁柏的比較展開。』  \r\n下一段的開頭:『紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上...』\r\n回覆：『很好，你觀察得很仔細！扁柏的葉子確實比較展開。那我們再看細節，紅檜的葉子細小而且排列緊密，像鱗片一樣貼在枝條上』\r\n\r\n請依照這個方式繼續生成互動回覆\r\n\r\n# Output Format\r\n\r\n請直接輸出一段互動回覆的句子。"
            }
        };
    }

    public async void SendRequest()
    {
        var req = new CreateChatCompletionRequest
        {
            Model = "gpt-4o-mini",
            Messages = messages,
            Temperature = 0.5f,
        };
        var res = await openai.CreateChatCompletion(req);
        Debug.Log(res.Choices[0].Message.Content);
        TextToSpeach.toSpeach(res.Choices[0].Message.Content);
        messages.Add(new ChatMessage()
        {
            Role = "assistant",
            Content = res.Choices[0].Message.Content
        });
    }
    public async Task speachToText(byte[] data)
    {

        var req = new CreateAudioTranscriptionsRequest
        {
            FileData = new FileData() { Data = data, Name = "audio.wav" },
            // File = Application.persistentDataPath + "/" + fileName,
            Model = "whisper-1",
            Language = "zh"
        };
        var res = await openai.CreateAudioTranscription(req);

        Debug.Log(string.Format("問題：『{0}』\r\n聽者回答：『{1}』\r\n下一段的開頭：『{2}』", questions[exhibitIndex, paragraphIndex], res.Text, next_intro_start[exhibitIndex, paragraphIndex]));
        messages.Add(new ChatMessage()
        {
            Role = "user",
            Content = string.Format("問題：『{0}』\r\n聽者回答：『{1}』\r\n下一段的開頭：『{2}』", questions[exhibitIndex, paragraphIndex], res.Text, next_intro_start[exhibitIndex, paragraphIndex])
        });
        var req2 = new CreateChatCompletionRequest
        {
            Model = "gpt-4o-mini",
            Messages = messages,
            Temperature = 0.5f,
        };
        var res2 = await openai.CreateChatCompletion(req2);
        Debug.Log(res2.Choices[0].Message.Content);
        //TextToSpeach.toSpeach(res2.Choices[0].Message.Content);
        playNextParagraph(res2.Choices[0].Message.Content);
    }
}
