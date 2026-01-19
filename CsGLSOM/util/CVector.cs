using System;

namespace SOM.Util
{

  /// <summary>
  /// Ponint Class
  /// </summary>
  [Serializable]
  public class Point
  {
    public float x, y, z;
    public Point(float X, float Y, float Z)
    {
      x = X; y = Y; z = Z;
    }
  }

  /// <summary>
  /// Summary description for CVector.
  /// </summary>
  [Serializable]
  public class CVector
  {
    public float x, y, z;
    public CVector()
    {
      x = 0f; y = 0f; z = 0f;
    }

    public CVector(float X, float Y, float Z)
    {
      x = X; y = Y; z = Z;
    }

    public CVector(float X, float Y)
    {
      x = X; y = Y; z = 0f;
    }


    public CVector(SOM.Util.Point p)
    {
      x = p.x; y = p.y; z = p.z;
    }

    public CVector(double[] p)
    {
      if (p.Length == 3)
      {
        x = (float)p[0];
        y = (float)p[1];
        z = (float)p[2];
      }
      else if (p.Length == 2)
      {
        x = (float)p[0];
        y = (float)p[1];
        z = 0f;
      }
    }

    public double magnitude()
    {
      return Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2) + Math.Pow(z, 2));
    }

    public double magnitude2()
    {
      return (Math.Pow(x, 2) + Math.Pow(y, 2) + Math.Pow(z, 2));
    }

    // Here we overload the + operator so we can add vectors together 
    static public CVector operator +(CVector vVector, CVector vVector1)
    {
      // Return the added vectors result.
      return new CVector(vVector.x + vVector1.x, vVector.y + vVector1.y, vVector.z + vVector1.z);
    }

    // Here we overload the - operator so we can subtract vectors 
    static public CVector operator -(CVector vVector, CVector vVector1)
    {
      // Return the subtracted vectors result
      //return new CVector(vVector.x - vVector1.x, vVector.y - vVector1.y, vVector.z - vVector1.z);      
      return new CVector(vVector.x - vVector1.x, vVector.y - vVector1.y, vVector.z - vVector1.z);
    }


    // Here we overload the * operator so we can multiply by scalars
    static public CVector operator *(CVector vVector, float num)
    {
      // Return the scaled vector
      return new CVector(vVector.x * num, vVector.y * num, vVector.z * num);
    }

    // Here we overload the / operator so we can divide by a scalar
    static public CVector operator /(CVector vVector, float num)
    {
      // Return the scale vector
      return new CVector(vVector.x / num, vVector.y / num, vVector.z / num);
    }


    /// <summary>
    /// This returns a perpendicular vector from 2 given vectors by taking the cross product.
    /// </summary>
    /// <param name="vVector1">The vector</param>
    /// <param name="vVector2">Te other vector</param>
    /// <returns>the cross product</returns>
    static public CVector Cross(CVector vVector1, CVector vVector2)
    {
      CVector vNormal = new CVector(); ;
      // Calculate the cross product with the non communitive equation
      vNormal.x = ((vVector1.y * vVector2.z) - (vVector1.z * vVector2.y));
      vNormal.y = ((vVector1.z * vVector2.x) - (vVector1.x * vVector2.z));
      vNormal.z = ((vVector1.x * vVector2.y) - (vVector1.y * vVector2.x));
      // Return the cross product
      return vNormal;
    }

    /// <summary>
    /// This returns the magnitude of a vector
    /// </summary>
    /// <param name="vNormal"></param>
    /// <returns></returns>
    static public float Magnitude(CVector vNormal)
    {
      // Here is the equation:  magnitude = sqrt(V.x^2 + V.y^2 + V.z^2) : Where V is the vector
      return (float)Math.Sqrt((vNormal.x * vNormal.x) +
        (vNormal.y * vNormal.y) + (vNormal.z * vNormal.z));
    }

    /// <summary>
    /// This returns a normalize vector (the identity vector in that direction of the given Vector)
    /// </summary>
    static public CVector Normalize(CVector vVector)
    {
      // Get the magnitude of our normal
      float magnitude = Magnitude(vVector);
      // Now that we have the magnitude, we can divide our vector by that magnitude.
      // That will make our vector a total length of 1.  
      vVector = vVector / magnitude;
      // Finally, return our normalized vector
      return vVector;
    }

    public double[] toDoubleArray()
    {
      double[] result = new double[3];
      result[0] = x;
      result[1] = y;
      result[2] = z;
      return result;
    }
  }
}
