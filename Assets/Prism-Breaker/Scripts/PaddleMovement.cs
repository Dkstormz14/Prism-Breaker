using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleMovement : MonoBehaviour
{
    Vector2 m_directionInput;


      void PlayerInput()
        {
      if (Input.GetKey(KeyCode.W))
       {
           m_directionInput = new Vector2(m_directionInput.x, 1);
      }
      else if (Input.GetKey(KeyCode.S))
       {
          m_directionInput = new Vector2(m_directionInput.x, -1);
      }
      else
       {
           m_directionInput = new Vector2(m_directionInput.x, 0);
       }
       if (Input.GetKey(KeyCode.A))
       {
          m_directionInput = new Vector2(-1, m_directionInput.y);
       }
       else if (Input.GetKey(KeyCode.D))
      {
          m_directionInput = new Vector2(1,m_directionInput.y);
        }
       else
      {
            m_directionInput = new Vector2(0, m_directionInput.y);
      }
     } 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // PlayerInput();
    }

    public void OnMove(InputValue value)
    {
        m_directionInput = value.Get<Vector2>();
    }

}

