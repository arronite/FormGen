'use client';
import AuthTitle from '@features/auth/Title';
import { Card, Flex, Layout } from 'antd';

const { Content } = Layout;

export default function AuthLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <>
      <Layout style={{ minHeight: '100vh' }}>
        <Content
          style={{
            display: 'flex',
            justifyContent: 'center',
            alignItems: 'center',
            height: '100%',
          }}
        >
          <Card style={{ minWidth: '350px' }}>
            <Flex vertical>
              <AuthTitle />
              {children}
            </Flex>
          </Card>
        </Content>
      </Layout>
    </>
  );
}
