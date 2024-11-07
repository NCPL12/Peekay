import React from 'react'
import { CFooter } from '@coreui/react'

const TheFooter = () => {
  return (
    <CFooter fixed={false}>
      <div>
              <a href="https://tek-nika.com/" target="_blank" rel="noopener noreferrer">Teknika</a>
        <span className="ml-1">&copy; 2022.</span>
      </div>
      <div className="mfs-auto">
        <span className="mr-1">Powered by</span>
              <a href="https://tek-nika.com/" target="_blank" rel="noopener noreferrer">Teknika</a>
      </div>
    </CFooter>
  )
}

export default React.memo(TheFooter)
