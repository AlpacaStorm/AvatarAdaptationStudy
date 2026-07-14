using UnityEngine;

public class TransformPlayer : MonoBehaviour
{
    public Transform[] targets = new Transform[3]; // 要重播動作的3個物件
    public TransformRecording idle,talk1,talk2,talk3,complete;
    public bool isPlaying = true;
    public int currentFrame = 0;
    public TransformRecording.FrameData lerpStartFrame, lerpEndFrame;
    private int lerpLength = 60;
    public bool isLerping = false;
    public int lerpCount;
    public bool isComplete = false;
    private int lastRand = -1;
    public TransformRecording curMove, nextMove, nextNextMove;
    public enum moves { idle, talk, complete }
    public moves cur,next,nextNext;
    private float timer = 0f;
    private float frameInterval = 1f / 60f;
    private void Start()
    {
        curMove = nextMove = nextNextMove = idle;
        cur = next = nextNext = moves.idle;
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= frameInterval)
        {
            timer -= frameInterval;
            if (!isLerping)
            {
                if (TextToSpeach.isSpeaking)
                {
                    SetRandomAnimation();
                }
                else if (isComplete)
                {
                    next = moves.complete;
                    nextMove = complete;
                    isComplete = false;
                }
                else
                {
                    next = moves.idle;
                    nextMove = idle;
                }
                if (currentFrame >= curMove.frames.Count || cur != next)
                {
                    isLerping = true;
                    lerpStartFrame = curMove.frames[currentFrame - 1];
                    lerpEndFrame = nextMove.frames[0];
                    lerpCount = 0;
                    currentFrame = 0;
                }
                else
                {
                    ApplyFrame(curMove.frames[currentFrame]);
                    currentFrame++;
                }
            }
            else
            {
                lerpCount++;
                if (lerpCount > lerpLength)
                {
                    isLerping = false;
                    curMove = nextMove;
                    cur = next;
                    next = nextNext;
                    lerpCount = 0;
                    currentFrame = 0;
                }
                else for (int i = 0; i < 3; i++)
                    {
                        targets[i].localPosition = Vector3.Lerp(lerpStartFrame.positions[i], lerpEndFrame.positions[i], (float)lerpCount / lerpLength);
                        targets[i].localRotation = Quaternion.Slerp(lerpStartFrame.rotations[i], lerpEndFrame.rotations[i], (float)lerpCount / lerpLength);
                    }

            }
        }
    }

    void ApplyFrame(TransformRecording.FrameData frame)
    {
        for (int i = 0; i < 3; i++)
        {
            targets[i].localPosition = frame.positions[i];
            targets[i].localRotation = frame.rotations[i];
        }
    }
    void SetRandomAnimation()
    {
        next = moves.talk;
        int rand;
        do
        {
            rand = Random.Range(0, 3);
        } while (rand == lastRand);

        lastRand = rand;
        switch (rand)
        {
            case 0:
                nextMove = talk1;
                break;
            case 1:
                nextMove = talk2;
                break;
            case 2:
                nextMove = talk3;
                break;
        }
    }
}