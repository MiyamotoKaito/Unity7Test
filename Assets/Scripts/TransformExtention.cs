using UnityEngine;

/// <summary>
///  extentionを使うためのクラス
/// </summary>
public static class TransformExtention
{
    /// <summary>
    ///  this　で型指定をしなくて済むようになった
    /// </summary>
    /// <param name="transform"></param>
    extension (Transform transform)
    {
        public Vector3 GetVector3()
        {
            return new Vector3(transform.position.x, transform.position.y, transform.position.z);
        }
    }
}
