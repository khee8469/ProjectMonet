
// 데이터 테이블 ID 매핑
using System.IO;
using UnityEngine;

/// <summary>
/// 데이터 매핑용 스크립트
/// </summary>
namespace Jc
{
    public static class DataID
    {
        // NPC ID
        public const int NPC = 1220000;
        // 퀘스트 ID
        public const int QUEST = 1510000;
        // 퀘스트 리스트 ID
        public const int QUEST_LIST = 2510000;
        // 나레이션 번들 ID
        public const int NARRATION_BUNDLE = 1600000;
        // 노말 나레이션 번들 ID
        public const int NARRATION_BUNDLE_NORMAL = 1000;
        // 나레이션 ID
        public const int NARRATION = 1610000;
        // 노말 나레이션 ID
        public const int NARRATION_NORMAL = 10000;

        // 퍼즐 나레이션 더미 ID (추후 수정예정)
        public const int NARRATION_PUZZLE = 1640000;

        // 아이템 더미 ID (추후 수정예정)
        public const int ITEM = 10000;

        // BGM ID
        public const int BGM = 5000000;
        // System SFX ID
        public const int SYSTEM_SFX = 5100000;
        // Puzzle SFX ID
        public const int PUZZLE_SFX = 5200000;
        // Door SFX ID 
        public const int DOOR_SFX = 5300000;
    }

    public static class SystemPath
    {
        public static string GetPath(string fileName)
        {
#if UNITY_EDITOR
            return Path.Combine(Application.dataPath, fileName);
#else
            return Path.Combine(Application.persistentDataPath, fileName);
#endif
        }
    }

    public static class DataPath
    {
        // 로컬 데이터 저장폴더
        public const string LocalDirectory = "UserData";
        // Json 스테이지 데이터
        public const string StageData = "UserData/StageData.txt";
        // Json 퍼즐 데이터
        public const string LocalPuzzleData = "UserData/PuzzleData.txt";
        // 아이템 정보 데이터
        public const string LocalItemInfoData = "UserData/ItemInfoData.txt";
        // Json 채색 캔버스 데이터
        public const string LocalCanvasData = "UserData/CanvasData.txt";
        // Json 플레이어블 데이터
        public const string LocalQuestData = "UserData/Quest_ListDT.csv";
        // Json Miniature 위치 데이터
        public const string LocalMiniatureData = "UserData/MiniatureDT.csv";
        // Json Cinematic 데이터
        public const string LocalCinematicData = "UserData/CinematicData.txt";
    }

    public static class ResourcesPath
    {
        // 나레이션 번들 DT
        public const string NarrationBundleData = "DataTable/NarrationBundleDT";
        // 나레이션 DT
        public const string NarrationData = "DataTable/NarrationDT";
        // 퀘스트 DT
        public const string QuestData = "DataTable/QuestDT";
        // NPC DT
        public const string NPCData = "DataTable/NPCDT";
    }
}
