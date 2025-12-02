<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:template match="/">
		<html>
			<body>
				<h2>Мережна газета факультету</h2>
				<table border="1">
					<tr bgcolor="#9acd32">
						<th>Назва</th>
						<th>Автор</th>
						<th>Анотація</th>
						<th>Файл</th>
					</tr>
					<xsl:for-each select="Newspaper/Article">
						<tr>
							<td>
								<xsl:value-of select="@Title"/>
							</td>
							<td>
								<xsl:value-of select="@Author"/>
							</td>
							<td>
								<xsl:value-of select="Annotation"/>
							</td>
							<td>
								<xsl:value-of select="FilePath"/>
							</td>
						</tr>
					</xsl:for-each>
				</table>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>