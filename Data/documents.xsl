<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"
  xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:template match="/">
    <html>
      <head>
        <title>Archive documents</title>
      </head>
      <body>
        <h1>Electronic faculty archive</h1>
        <table border="1" cellpadding="4" cellspacing="0">
          <tr>
            <th>Id</th>
            <th>Title</th>
            <th>Author</th>
            <th>Faculty</th>
            <th>Type</th>
            <th>Created</th>
          </tr>
          <xsl:for-each select="archive/document">
            <tr>
              <td><xsl:value-of select="@id" /></td>
              <td><xsl:value-of select="@title" /></td>
              <td><xsl:value-of select="@author" /></td>
              <td><xsl:value-of select="@faculty" /></td>
              <td><xsl:value-of select="@type" /></td>
              <td><xsl:value-of select="@created" /></td>
            </tr>
          </xsl:for-each>
        </table>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
