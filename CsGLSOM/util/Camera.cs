using System;
using CsGL.OpenGL;

namespace SOM.Util
{	
	/// <summary>
	/// Summary description for Camera.
	/// </summary>
	public class Camera
	{				
		/// <summary>
		/// The camera's position
		/// </summary>
		public CVector m_vPosition;
		/// <summary>
		/// The camera's view
		/// </summary>
		public CVector m_vView;
		/// <summary>
		///  The camera's up vector
		/// </summary>
		public CVector m_vUpVector;			
		/// <summary>
		/// The camera's strafe vector
		/// </summary>
		public CVector m_vStrafe;		

		//initial values
		CVector vZero = new CVector(0.0f, 0.0f, 20.0f);		// Init a vVector to 0 0 0 for our position
		CVector vView = new CVector(0.0f, 0.0f, 0.0f);		// Init a starting view vVector (looking up and out the screen) 
		CVector vUp   = new CVector(0.0f, 1.0f, 0.0f);		// Init a standard up vVector (Rarely ever changes)
/*
		//initial values
		CVector vZero = new CVector(2.0f, 2.0f, 10.0f);		// Init a vVector to 0 0 0 for our position
		CVector vView = new CVector(2.0f, 2.0f, 0.0f);		// Init a starting view vVector (looking up and out the screen) 
		CVector vUp   = new CVector(0.0f, 1.0f, 0.0f);		// Init a standard up vVector (Rarely ever changes)
*/
		public Camera()
		{
			//
			// TODO: Add constructor logic here
			//			
			initialsValues();
		}		

		public void initialsValues()
		{
			m_vPosition	= vZero;				// Init the position to zero
			m_vView		= vView;					// Init the view to a std starting view
			m_vUpVector	= vUp;					// Init the UpVector
		}

		public void initValuesCam()
		{
			CVector vZero = new CVector(0.0f, 0.0f, 10.0f);		// Init a vVector to 0 0 0 for our position
			CVector vView = new CVector(0.0f, 0.0f, 0.0f);		// Init a starting view vVector (looking up and out the screen) 
			CVector vUp   = new CVector(0.0f, 1.0f, 0.0f);	
			Look();
		}
		

		/// <summary>
		/// 	This function sets the camera's position and view and up vVector.
		/// </summary>
		/// <param name="positionX"></param>
		/// <param name="positionY"></param>
		/// <param name="positionZ"></param>
		/// <param name="viewX"></param>
		/// <param name="viewY"></param>
		/// <param name="viewZ"></param>
		/// <param name="upVectorX"></param>
		/// <param name="upVectorY"></param>
		/// <param name="upVectorZ"></param>
		private void PositionCamera(float positionX, float positionY, float positionZ,
			float viewX,     float viewY,     float viewZ,
			float upVectorX, float upVectorY, float upVectorZ)
		{
			CVector vPosition	= new CVector(positionX, positionY, positionZ);
			CVector vView		= new CVector(viewX, viewY, viewZ);
			CVector vUpVector	= new CVector(upVectorX, upVectorY, upVectorZ);
			// The code above just makes it cleaner to set the variables.
			// Otherwise we would have to set each variable x y and z.
			m_vPosition = vPosition;					// Assign the position
			m_vView     = vView;						// Assign the view
			m_vUpVector = vUpVector;					// Assign the up vector
		}	

		///////////////////////////////// ROTATE VIEW \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*
		/////
		/////	This rotates the view around the position using an axis-angle rotation
		/////
		///////////////////////////////// ROTATE VIEW \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*

		public void RotateView(float angle, float x, float y, float z)
		{
			CVector vNewView = new CVector();

			// Get the view vector (The direction we are facing)
			CVector vView = m_vView - m_vPosition;		

			// Calculate the sine and cosine of the angle once
			float cosTheta = (float)Math.Cos(angle);
			float sinTheta = (float)Math.Sin(angle);

			// Find the new x position for the new rotated point
			vNewView.x  = (cosTheta + (1 - cosTheta) * x * x)		* vView.x;
			vNewView.x += ((1 - cosTheta) * x * y - z * sinTheta)	* vView.y;
			vNewView.x += ((1 - cosTheta) * x * z + y * sinTheta)	* vView.z;

			// Find the new y position for the new rotated point
			vNewView.y  = ((1 - cosTheta) * x * y + z * sinTheta)	* vView.x;
			vNewView.y += (cosTheta + (1 - cosTheta) * y * y)		* vView.y;
			vNewView.y += ((1 - cosTheta) * y * z - x * sinTheta)	* vView.z;

			// Find the new z position for the new rotated point
			vNewView.z  = ((1 - cosTheta) * x * z - y * sinTheta)	* vView.x;
			vNewView.z += ((1 - cosTheta) * y * z + x * sinTheta)	* vView.y;
			vNewView.z += (cosTheta + (1 - cosTheta) * z * z)		* vView.z;
			// Now we just add the newly rotated vector to our position to set
			// our new rotated view of our camera.
			m_vView = m_vPosition + vNewView;
		}

		public void RotatePosition(float angle, float x, float y, float z)
		{
			CVector vNewView = new CVector();

			// Get the view vector (The direction we are facing)
			CVector vView = m_vPosition - m_vView;

			// Calculate the sine and cosine of the angle once
			float cosTheta = (float)Math.Cos(angle);
			float sinTheta = (float)Math.Sin(angle);

			// Find the new x position for the new rotated point
			vNewView.x  = (cosTheta + (1 - cosTheta) * x * x)		* vView.x;
			vNewView.x += ((1 - cosTheta) * x * y - z * sinTheta)	* vView.y;
			vNewView.x += ((1 - cosTheta) * x * z + y * sinTheta)	* vView.z;

			// Find the new y position for the new rotated point
			vNewView.y  = ((1 - cosTheta) * x * y + z * sinTheta)	* vView.x;
			vNewView.y += (cosTheta + (1 - cosTheta) * y * y)		* vView.y;
			vNewView.y += ((1 - cosTheta) * y * z - x * sinTheta)	* vView.z;

			// Find the new z position for the new rotated point
			vNewView.z  = ((1 - cosTheta) * x * z - y * sinTheta)	* vView.x;
			vNewView.z += ((1 - cosTheta) * y * z + x * sinTheta)	* vView.y;
			vNewView.z += (cosTheta + (1 - cosTheta) * z * z)		* vView.z;
			// Now we just add the newly rotated vector to our position to set
			// our new rotated view of our camera.
			m_vPosition = m_vView + vNewView;
		}

	
		///////////////////////////////// STRAFE CAMERA \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*
		/////
		/////	This strafes the camera left and right depending on the speed (-/+)
			/////
		///////////////////////////////// STRAFE CAMERA \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*

		public void StrafeCamera(float speed)
		{	
			// Add the strafe vector to our position
			m_vPosition.x += m_vStrafe.x * speed;
			m_vPosition.z += m_vStrafe.z * speed;

			// Add the strafe vector to our view
			m_vView.x += m_vStrafe.x * speed;
			m_vView.z += m_vStrafe.z * speed;
		}


		///////////////////////////////// MOVE CAMERA \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*
		/////
		/////	This will move the camera forward or backward depending on the speed
		/////
		///////////////////////////////// MOVE CAMERA \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\*

		public void MoveCamera(float speed)
		{

			// Get the current view vector (the direction we are looking)
			CVector vVector = m_vView - m_vPosition;
			vVector =CVector.Normalize(vVector);
			m_vPosition.x += vVector.x * speed;		// Add our acceleration to our position's X
			m_vPosition.z += vVector.z * speed;		// Add our acceleration to our position's Z
			//Para que no cambie la la vista de la camara
			//m_vView.x += vVector.x * speed;			// Add our acceleration to our view's X
			//m_vView.z += vVector.z * speed;			// Add our acceleration to our view's Z
		}	


		/// <summary>
		/// This updates the camera according to the 
		/// </summary>
		public void Look()
		{
			// Give openGL our camera position, then camera view, then camera up vector
			GLU.gluLookAt(m_vPosition.x, m_vPosition.y, m_vPosition.z,	
			m_vView.x,	 m_vView.y,     m_vView.z,	
			m_vUpVector.x, m_vUpVector.y, m_vUpVector.z);

      //float[] position = { m_vPosition.x + 4, m_vPosition.y + 4f, m_vPosition.z + 1, 0f };
      //GL.glLightfv(GL.GL_LIGHT0, GL.GL_POSITION, position);
		}
	}
}
